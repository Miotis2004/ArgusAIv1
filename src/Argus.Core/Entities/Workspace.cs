using System;

namespace Argus.Core.Entities
{
    public class Workspace
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties (not virtual, we won't use lazy loading)
        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    }
}
