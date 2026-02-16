using System;
using Argus.Core.Enums;

namespace Argus.Core.DTOs
{
    public class ChatRequest
    {
        public Guid WorkspaceId { get; set; }
        public Guid? ConversationId { get; set; }
        public string Message { get; set; }
        public RunMode Mode { get; set; } = RunMode.Answer;
        public string Model { get; set; } = "gpt-oss:20b";
    }
}
