using System;
using System.Threading;
using System.Threading.Tasks;
using Argus.Core.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Argus.IngestionFn.Functions
{
    public class DocumentProcessorFunction
    {
        private readonly ILogger _logger;
        private readonly IDocumentService _documentService;

        public DocumentProcessorFunction(ILoggerFactory loggerFactory, IDocumentService documentService)
        {
            _logger = loggerFactory.CreateLogger<DocumentProcessorFunction>();
            _documentService = documentService;
        }

        [Function("ProcessDocument")]
        public async Task Run([QueueTrigger("document-ingestion", Connection = "AzureWebJobsStorage")] string myQueueItem)
        {
            _logger.LogInformation($"C# Queue trigger function processed: {myQueueItem}");

            if (Guid.TryParse(myQueueItem, out Guid documentId))
            {
                try
                {
                    await _documentService.IngestAsync(documentId, CancellationToken.None);
                    _logger.LogInformation($"Successfully ingested document {documentId}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error ingesting document {documentId}");
                    throw;
                }
            }
            else
            {
                _logger.LogWarning($"Invalid document ID in queue: {myQueueItem}");
            }
        }
    }
}
