using Argus.Core.Entities;
using Argus.Core.Interfaces;
using Argus.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Argus.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly AppDbContext _context;

        public DocumentsController(IDocumentService documentService, AppDbContext context)
        {
            _documentService = documentService;
            _context = context;
        }

        [HttpGet("{workspaceId}")]
        public async Task<ActionResult<IEnumerable<Document>>> GetDocuments(Guid workspaceId)
        {
            return await _context.Documents
                .Where(d => d.WorkspaceId == workspaceId)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();
        }

        [HttpPost("{workspaceId}/upload")]
        public async Task<ActionResult<Document>> Upload(Guid workspaceId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            using var stream = file.OpenReadStream();
            var document = await _documentService.UploadAsync(workspaceId, file.FileName, stream, file.ContentType);

            return CreatedAtAction(nameof(GetDocuments), new { workspaceId = workspaceId }, document);
        }
    }
}
