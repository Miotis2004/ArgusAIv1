using System.Collections.Generic;
using System.Threading.Tasks;
using Argus.Core.Entities;
using Argus.Infrastructure.AI;
using Xunit;

namespace Argus.Tests
{
    public class MockLLMClientTests
    {
        [Fact]
        public async Task GenerateAsync_ReturnsMockResponse()
        {
            var client = new MockLLMClient();
            var response = await client.GenerateAsync("test");
            Assert.Contains("Response to: test", response);
        }

        [Fact]
        public async Task StreamChatAsync_ReturnsTokens()
        {
            var client = new MockLLMClient();
            var messages = new List<Message> { new Message { Content = "hello" } };

            int count = 0;
            await foreach (var token in client.StreamChatAsync(messages))
            {
                count++;
            }
            Assert.True(count > 0);
        }
    }
}
