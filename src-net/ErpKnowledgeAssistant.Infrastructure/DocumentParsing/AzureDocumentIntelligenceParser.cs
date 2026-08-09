using Azure;
using Azure.AI.DocumentIntelligence;
using Azure.Identity;
using ErpKnowledgeAssistant.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Infrastructure.DocumentParsing
{
    public class AzureDocumentIntelligenceParser : IDocumentParser
    {
        private readonly DocumentIntelligenceClient _client;

        public AzureDocumentIntelligenceParser(string endpoint)
        {
            var credential = new DefaultAzureCredential();
            _client = new DocumentIntelligenceClient(new Uri(endpoint), credential);
        }

        public async Task<IEnumerable<string>> ParseTextAsync(Stream documentStream, string fileName, CancellationToken cancellation = default)
        {
            // Use the "prebuilt-read" model to extract text
            var content = BinaryData.FromStream(documentStream);
            var operation = await _client.AnalyzeDocumentAsync(
                WaitUntil.Completed,
                "prebuilt-read",
                content,
                cancellationToken: cancellation
            );

            var result = operation.Value;
            var paragraphs = result.Paragraphs?.Select(p => p.Content).Where(p => !string.IsNullOrEmpty(p)) ?? Enumerable.Empty<string>();
            return paragraphs;
        }
    }
}
