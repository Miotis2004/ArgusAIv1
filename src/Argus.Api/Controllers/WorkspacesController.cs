using Argus.Core.Entities;
using Argus.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Argus.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkspacesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkspacesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Workspace>>> GetWorkspaces()
        {
            return await _context.Workspaces.OrderByDescending(w => w.CreatedAt).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Workspace>> GetWorkspace(Guid id)
        {
            var workspace = await _context.Workspaces.FindAsync(id);

            if (workspace == null)
            {
                return NotFound();
            }

            return workspace;
        }

        [HttpPost]
        public async Task<ActionResult<Workspace>> CreateWorkspace([FromBody] string name)
        {
            var workspace = new Workspace
            {
                Name = name
            };

            _context.Workspaces.Add(workspace);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWorkspace), new { id = workspace.Id }, workspace);
        }
    }
}
