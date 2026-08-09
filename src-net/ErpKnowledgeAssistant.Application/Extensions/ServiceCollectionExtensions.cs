using ErpKnowledgeAssistant.Application.Handlers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IngestUrlCommandHandler>();
            services.AddScoped<AskQuestionQueryHandler>();

            return services;
        }
    }
}
