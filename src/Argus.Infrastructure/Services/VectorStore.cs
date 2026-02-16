using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Entities;
using Argus.Core.Interfaces;
using Argus.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace Argus.Infrastructure.Services
{
    public class VectorStore : IVectorStore
    {
        private readonly AppDbContext _context;

        public VectorStore(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveChunksAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default)
        {
            await _context.DocumentChunks.AddRangeAsync(chunks, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<DocumentChunk>> SearchAsync(Guid workspaceId, float[] queryVector, int limit = 5, CancellationToken cancellationToken = default)
        {
            var vector = new Vector(queryVector);

            return await _context.DocumentChunks
                .Include(c => c.Document)
                .Where(c => c.Document.WorkspaceId == workspaceId)
                .OrderBy(c => c.Embedding.CosineDistance(vector))
                .Take(limit)
                .ToListAsync(cancellationToken);
        }
    }
}
