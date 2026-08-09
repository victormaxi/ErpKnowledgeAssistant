using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace ErpKnowledgeAssistant.Infrastructure.AI
{
    public static class AzureOpenAIServices
    {
        public static IServiceCollection AddAzureOpenAIServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Keep this registration minimal so the project remains buildable.
            // Concrete OpenAI client wiring can be implemented later when package compatibility is verified.
            _ = configuration["AzureOpenAI:Endpoint"] ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is missing.");

            return services;
        }
    }
}
