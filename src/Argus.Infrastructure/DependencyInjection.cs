using Argus.Core.Interfaces;
using Argus.Infrastructure.AI;
using Argus.Infrastructure.Data;
using Argus.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace Argus.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString, o => o.UseVector()));

            services.AddScoped<IVectorStore, VectorStore>();
            services.AddScoped<IDocumentService, DocumentService>();

            // Register LLM Client
            // For now, we register OllamaClient. In tests we can swap.
            // We'll use HttpClient for OllamaClient
            services.AddHttpClient<OllamaClient>();
            services.AddScoped<ILLMClient, OllamaClient>();
            // services.AddScoped<ILLMClient, MockLLMClient>(); // Uncomment for mock

            return services;
        }
    }
}
