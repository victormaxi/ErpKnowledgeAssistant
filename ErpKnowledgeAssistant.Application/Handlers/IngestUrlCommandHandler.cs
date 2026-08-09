using ErpKnowledgeAssistant.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.AI;
using ErpKnowledgeAssistant.Domain.Exceptions;
using ErpKnowledgeAssistant.Domain.Entities;

namespace ErpKnowledgeAssistant.Application.Handlers
{
    public class IngestUrlCommandHandler(
        IErpScraper scraper,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        IKnowledgeStore knowledgeStore
        )

    {
        public async Task HandleAsync(string url, CancellationToken cancellationToken = default)
        {
            // 1. Scrape the text from the URL
            var rawTexts = await scraper.ScrapeTextAsync(url, cancellationToken);
            if (!rawTexts.Any())
                throw new KnowledgeIngestionException("No chunks generated from the URL. Please check the URL and try again.");

            // 2. Split the text into chunks
            var chunks = rawTexts.SelectMany(text => SplitTextIntoChunks(text, 512)).ToList();
            if (!chunks.Any())
                throw new KnowledgeIngestionException("No chunks generated from the URL. Please check the URL and try again.");

            // 3. Generate embeddings for each chunk
            var embeddings = chunks.Select(async text =>
            {
                var embedding = await embeddingGenerator.GenerateAsync(text, cancellationToken: cancellationToken);
                return new ErpKnowledgeChunk(
                    Id : Guid.NewGuid().ToString(),
                    Text : text,
                    SourceUrl : url,
                    DocumentName : url,
                    Embedding : embedding.Vector.ToArray()
                );
            });

            var knowledgeChunks = await Task.WhenAll(embeddings);

            // 4. Store the chunks in the knowledge store
            await knowledgeStore.AddChunksAsync(knowledgeChunks, cancellationToken);
        }

        private IEnumerable<string> SplitTextIntoChunks(string text, int chunkSize = 1000)
        {
            // Simple splitting by words; in practice, you might want to use a more sophisticated method to avoid cutting off sentences or paragraphs.

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < words.Length; i+= chunkSize) 
                yield return string.Join(" ", words.Skip(i).Take(chunkSize));
            //for (int i = 0; i < text.Length; i += chunkSize)
            //{
            //    yield return text.Substring(i, Math.Min(chunkSize, text.Length - i));
            //}
        }
    }
}
