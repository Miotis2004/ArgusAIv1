using System;
using Pgvector;

namespace Argus.Core.Entities
{
    public class DocumentChunk
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public Document Document { get; set; }
        public int ChunkIndex { get; set; }
        public string Text { get; set; }

        // This will be mapped to a vector column in Postgres
        public Vector? Embedding { get; set; }
    }
}
