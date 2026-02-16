using System;
using Argus.Core.Enums;

namespace Argus.Core.Entities
{
    public class Run
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public RunMode Mode { get; set; }
        public string Model { get; set; }
        public string Prompt { get; set; }
        public string Completion { get; set; }
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public long DurationMs { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relationships
        public ICollection<Message> GeneratedMessages { get; set; } = new List<Message>();
    }
}
