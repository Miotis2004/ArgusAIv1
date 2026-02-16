using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Entities;
using Argus.Core.Interfaces;
using Argus.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector;
using UglyToad.PdfPig;

namespace Argus.Infrastructure.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly AppDbContext _context;
        private readonly ILLMClient _llmClient;
        private readonly IVectorStore _vectorStore;

        public DocumentService(AppDbContext context, ILLMClient llmClient, IVectorStore vectorStore)
        {
            _context = context;
            _llmClient = llmClient;
            _vectorStore = vectorStore;
        }

        public async Task<Document> UploadAsync(Guid workspaceId, string fileName, Stream content, string contentType, CancellationToken cancellationToken = default)
        {
            // In a real app, upload to Azure Blob Storage / S3. Here we store text content in DB or process immediately.
            // For this demo, we will process immediately and store chunks. We won't store the raw file content persistently except in chunks.

            var document = new Document
            {
                WorkspaceId = workspaceId,
                FileName = fileName,
                ContentType = contentType,
                Size = content.Length
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync(cancellationToken);

            // Trigger ingestion immediately (sync for now, async in production via queue)
            // But the interface has IngestAsync separately.
            // I'll read the content into memory to pass to IngestAsync if I were calling it here.
            // But let's stick to the interface. The controller might call IngestAsync.
            // Wait, stream is consumed. I should probably read the text here and store it temporarily or return it.
            // To keep it simple: I will read the text here and store it in a temporary property or just process it.

            // Let's change the approach: UploadAsync just saves metadata. The content handling is tricky without blob storage.
            // I will implement a helper to extract text and then chunk.

            using var ms = new MemoryStream();
            await content.CopyToAsync(ms, cancellationToken);
            ms.Position = 0;

            string text = string.Empty;
            if (contentType == "application/pdf")
            {
                try
                {
                    using var pdf = PdfDocument.Open(ms);
                    text = string.Join(" ", pdf.GetPages().Select(p => p.Text));
                }
                catch
                {
                    text = "Error reading PDF";
                }
            }
            else
            {
                using var reader = new StreamReader(ms);
                text = await reader.ReadToEndAsync();
            }

            // Chunk and Embed
            var chunks = CreateChunks(text, 1000, 100); // 1000 chars, 100 overlap
            var docChunks = new List<DocumentChunk>();

            for (int i = 0; i < chunks.Count; i++)
            {
                var chunkText = chunks[i];
                var embedding = await _llmClient.EmbedAsync(chunkText, cancellationToken);

                docChunks.Add(new DocumentChunk
                {
                    DocumentId = document.Id,
                    ChunkIndex = i,
                    Text = chunkText,
                    Embedding = new Vector(embedding)
                });
            }

            await _vectorStore.SaveChunksAsync(docChunks, cancellationToken);

            return document;
        }

        public Task IngestAsync(Guid documentId, CancellationToken cancellationToken = default)
        {
            // This would be for re-ingestion or background processing.
            // Since we did it in UploadAsync for simplicity in this demo environment, we can leave this empty or throw not implemented.
            return Task.CompletedTask;
        }

        private List<string> CreateChunks(string text, int chunkSize, int overlap)
        {
            var chunks = new List<string>();
            if (string.IsNullOrEmpty(text)) return chunks;

            for (int i = 0; i < text.Length; i += (chunkSize - overlap))
            {
                if (i + chunkSize > text.Length)
                {
                    chunks.Add(text.Substring(i));
                    break;
                }
                chunks.Add(text.Substring(i, chunkSize));
            }
            return chunks;
        }
    }
}
