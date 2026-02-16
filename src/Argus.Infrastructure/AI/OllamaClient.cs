using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Argus.Core.Entities;
using Argus.Core.Interfaces;

namespace Argus.Infrastructure.AI
{
    public class OllamaClient : ILLMClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public OllamaClient(HttpClient httpClient, string baseUrl = "http://localhost:11434")
        {
            _httpClient = httpClient;
            _baseUrl = baseUrl;
        }

        public async Task<string> GenerateAsync(string prompt, string model = "gpt-oss:20b", CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = model,
                prompt = prompt,
                stream = false
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/generate", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<OllamaGenerateResponse>(json);
            return result?.Response ?? string.Empty;
        }

        public async IAsyncEnumerable<string> StreamChatAsync(List<Message> messages, string model = "gpt-oss:20b", [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = model,
                messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToList(),
                stream = true
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/api/chat") { Content = content };

            // Send asynchronously with ResponseHeadersRead to start reading the stream immediately
            using var response = await _httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var reader = new StreamReader(stream);

            while (!reader.EndOfStream)
            {
                if (cancellationToken.IsCancellationRequested) break;

                var line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var chunk = JsonSerializer.Deserialize<OllamaChatResponse>(line);
                if (chunk?.Message?.Content != null)
                {
                    yield return chunk.Message.Content;
                }

                if (chunk?.Done == true) break;
            }
        }

        public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = "gpt-oss:20b", // Ensure this model supports embeddings or use a dedicated embedding model like 'nomic-embed-text'
                prompt = text
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/embeddings", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<OllamaEmbeddingResponse>(json);

            // Convert double[] to float[]
            return result?.Embedding?.Select(d => (float)d).ToArray() ?? Array.Empty<float>();
        }

        // Response Models
        private class OllamaGenerateResponse
        {
            [JsonPropertyName("response")]
            public string Response { get; set; }
            [JsonPropertyName("done")]
            public bool Done { get; set; }
        }

        private class OllamaChatResponse
        {
            [JsonPropertyName("message")]
            public OllamaMessage Message { get; set; }
            [JsonPropertyName("done")]
            public bool Done { get; set; }
        }

        private class OllamaMessage
        {
            [JsonPropertyName("role")]
            public string Role { get; set; }
            [JsonPropertyName("content")]
            public string Content { get; set; }
        }

        private class OllamaEmbeddingResponse
        {
            [JsonPropertyName("embedding")]
            public double[] Embedding { get; set; }
        }
    }
}
