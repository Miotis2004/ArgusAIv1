using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Entities;
using Argus.Core.Interfaces;

namespace Argus.Infrastructure.AI
{
    public class MockLLMClient : ILLMClient
    {
        public async Task<string> GenerateAsync(string prompt, string model = "gpt-oss:20b", CancellationToken cancellationToken = default)
        {
            await Task.Delay(500, cancellationToken); // Simulate latency
            return $"[MOCK] Response to: {prompt}";
        }

        public async IAsyncEnumerable<string> StreamChatAsync(List<Message> messages, string model = "gpt-oss:20b", [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var lastMessage = messages.LastOrDefault()?.Content ?? "No message";
            var response = $"[MOCK STREAM] Thinking about: '{lastMessage}'... This is a simulated response from the mock client. It streams token by token.";

            var tokens = response.Split(' ');
            foreach (var token in tokens)
            {
                if (cancellationToken.IsCancellationRequested) yield break;
                await Task.Delay(100, cancellationToken); // Simulate token generation time
                yield return token + " ";
            }
        }

        public async Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default)
        {
            // Return a random vector of size 1536
            var random = new Random();
            var vector = new float[1536];
            for (int i = 0; i < 1536; i++)
            {
                vector[i] = (float)random.NextDouble();
            }
            return await Task.FromResult(vector);
        }
    }
}
