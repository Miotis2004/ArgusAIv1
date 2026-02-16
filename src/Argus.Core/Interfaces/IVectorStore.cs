using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Entities;

namespace Argus.Core.Interfaces
{
    public interface IVectorStore
    {
        Task SaveChunksAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default);
        Task<List<DocumentChunk>> SearchAsync(Guid workspaceId, float[] queryVector, int limit = 5, CancellationToken cancellationToken = default);
    }
}
