using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Entities;
using Argus.Core.Enums;

namespace Argus.Core.Interfaces
{
    public interface ILLMClient
    {
        // For generating a single completion
        Task<string> GenerateAsync(string prompt, string model = "gpt-oss:20b", CancellationToken cancellationToken = default);

        // For streaming responses (used in chat)
        IAsyncEnumerable<string> StreamChatAsync(List<Message> messages, string model = "gpt-oss:20b", CancellationToken cancellationToken = default);

        // For generating embeddings
        Task<float[]> EmbedAsync(string text, CancellationToken cancellationToken = default);
    }
}
