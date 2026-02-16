using System.Runtime.CompilerServices;
using System.Text;
using Argus.Core.DTOs;
using Argus.Core.Entities;
using Argus.Core.Enums;
using Argus.Core.Interfaces;
using Argus.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Argus.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RunsController : ControllerBase
    {
        private readonly ILLMClient _llmClient;
        private readonly IVectorStore _vectorStore;
        private readonly AppDbContext _context;

        public RunsController(ILLMClient llmClient, IVectorStore vectorStore, AppDbContext context)
        {
            _llmClient = llmClient;
            _vectorStore = vectorStore;
            _context = context;
        }

        [HttpPost("chat")]
        public async IAsyncEnumerable<ChatResponse> Chat([FromBody] ChatRequest request, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            // 1. Create Conversation if needed
            Conversation conversation;
            if (request.ConversationId.HasValue)
            {
                conversation = await _context.Conversations.FindAsync(request.ConversationId.Value);
                if (conversation == null) throw new Exception("Conversation not found");
            }
            else
            {
                conversation = new Conversation
                {
                    WorkspaceId = request.WorkspaceId,
                    Title = request.Message.Substring(0, Math.Min(30, request.Message.Length)) + "..."
                };
                _context.Conversations.Add(conversation);
                await _context.SaveChangesAsync(cancellationToken);
            }

            // 2. Save User Message
            var userMsg = new Message
            {
                ConversationId = conversation.Id,
                Role = "user",
                Content = request.Message
            };
            _context.Messages.Add(userMsg);
            await _context.SaveChangesAsync(cancellationToken);

            // 3. Retrieve Context (RAG)
            var embedding = await _llmClient.EmbedAsync(request.Message, cancellationToken);
            var chunks = await _vectorStore.SearchAsync(request.WorkspaceId, embedding, 3, cancellationToken);

            var contextBuilder = new StringBuilder();
            foreach (var chunk in chunks)
            {
                contextBuilder.AppendLine($"[Source: {chunk.Document.FileName}]");
                contextBuilder.AppendLine(chunk.Text);
                contextBuilder.AppendLine();
            }

            // 4. Construct Prompt
            var messages = new List<Message>();

            // System Prompt
            messages.Add(new Message
            {
                Role = "system",
                Content = $"You are a helpful assistant. Use the following context to answer the user's question. If the answer is not in the context, say you don't know.\n\nContext:\n{contextBuilder}"
            });

            // History (simplified: just last few messages + current)
            // In real app, fetch history.
            messages.Add(userMsg);

            // 5. Create Run Record
            var run = new Run
            {
                Mode = request.Mode,
                Model = request.Model,
                Prompt = request.Message, // Storing simplified prompt for now
                PromptTokens = 0, // Need tokenizer to count
            };
            _context.Runs.Add(run);
            await _context.SaveChangesAsync(cancellationToken);

            // 6. Stream Response
            var fullResponse = new StringBuilder();

            await foreach (var token in _llmClient.StreamChatAsync(messages, request.Model, cancellationToken))
            {
                fullResponse.Append(token);
                yield return new ChatResponse
                {
                    RunId = run.Id,
                    MessageId = Guid.Empty, // Will set later
                    Content = token,
                    IsDone = false
                };
            }

            // 7. Save Assistant Message & Update Run
            var assistantMsg = new Message
            {
                ConversationId = conversation.Id,
                Role = "assistant",
                Content = fullResponse.ToString(),
                RunId = run.Id
            };
            _context.Messages.Add(assistantMsg);

            run.Completion = fullResponse.ToString();
            run.CompletionTokens = 0; // Need tokenizer
            run.DurationMs = 0; // Calculate duration

            await _context.SaveChangesAsync(cancellationToken);

            yield return new ChatResponse
            {
                RunId = run.Id,
                MessageId = assistantMsg.Id,
                Content = "",
                IsDone = true
            };
        }
    }
}
