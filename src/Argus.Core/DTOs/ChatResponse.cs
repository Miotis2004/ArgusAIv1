using System;

namespace Argus.Core.DTOs
{
    public class ChatResponse
    {
        public Guid RunId { get; set; }
        public Guid MessageId { get; set; }
        public string Content { get; set; }
        public bool IsDone { get; set; }
    }
}
