using Azure.Identity;
using Azure.Search.Documents.Indexes;
using ErpKnowledgeAssistant.Application.Interfaces;
using ErpKnowledgeAssistant.Infrastructure.AI;
using ErpKnowledgeAssistant.Infrastructure.DocumentParsing;
using ErpKnowledgeAssistant.Infrastructure.Scraping;
using ErpKnowledgeAssistant.Infrastructure.VectorStore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace ErpKnowledgeAssistant.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. HTTP Client
            // Ensure AddHttpClient extension is available (requires Microsoft.Extensions.Http package)
            services.AddHttpClient<IErpScraper, HtmlAgilityPackScraper>();

            // 2. Document Parser
            var docIntelligenceEndpoint = configuration["AzureDocumentIntelligence:Endpoint"]
                ?? throw new InvalidOperationException("AzureDocumentIntelligence:Endpoint is missing.");
            services.AddSingleton<IDocumentParser>(_ => new AzureDocumentIntelligenceParser(docIntelligenceEndpoint));

            // 3. Register an in-memory knowledge store as a minimal, compile-safe default.
            //    This avoids a hard dependency on VectorData implementations during initial development.
            services.AddScoped<IKnowledgeStore, ErpKnowledgeAssistant.Infrastructure.VectorStore.InMemoryKnowledgeStore>();

            return services;
        }
    }
}