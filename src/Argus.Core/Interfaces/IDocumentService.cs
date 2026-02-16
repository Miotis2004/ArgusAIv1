using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Entities;

namespace Argus.Core.Interfaces
{
    public interface IDocumentService
    {
        Task<Document> UploadAsync(Guid workspaceId, string fileName, Stream content, string contentType, CancellationToken cancellationToken = default);
        Task IngestAsync(Guid documentId, CancellationToken cancellationToken = default);
    }
}
