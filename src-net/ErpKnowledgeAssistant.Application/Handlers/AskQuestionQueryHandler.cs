using ErpKnowledgeAssistant.Application.Interfaces;
using ErpKnowledgeAssistant.Domain.Entities;
using ErpKnowledgeAssistant.Domain.ValueObjects;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Application.Handlers
{
    public class AskQuestionQueryHandler(
        IKnowledgeStore knowledgeStore,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        IChatClient chatClient,
        IDocumentParser documentParser
        )
    {
        public async Task<ChatAnswer> HandleAsync(string userInput, Stream? documentStream = null, string? documentFileName = null, CancellationToken cancellationToken = default)
        {
            // If a document is provided, parse, embed, and store temporarily
            List<ErpKnowledgeChunk> temporaryChunks = [];

            if (documentStream is not null && !string.IsNullOrEmpty(documentFileName))
            {
                var parsedTexts = await documentParser.ParseTextAsync(documentStream, documentFileName, cancellationToken);
                var chunks = parsedTexts.SelectMany(text => SplitTextIntoChunks(text, 512)).ToList();

                if (chunks.Any())
                {
                    var embeddingTasks = chunks.Select(async text =>
                    {
                        var embedding = await embeddingGenerator.GenerateAsync(text, cancellationToken: cancellationToken);
                        return new ErpKnowledgeChunk
                        (
                            Id: Guid.NewGuid().ToString(),
                            Text: text,
                            SourceUrl: "uploaded-document",
                            DocumentName: documentFileName,
                            Embedding: embedding.Vector.ToArray()
                        );
                    });
                    temporaryChunks = (await Task.WhenAll( embeddingTasks )).ToList();

                    // For simplicity, we add these chunks to the store (consider a separate temporary collection)
                    // In production, you might store them in a seperate index or use a transient store

                    await knowledgeStore.AddChunksAsync( temporaryChunks, cancellationToken);
                }
            }

            // Search for relevant chunks
            var userEmbedding = await embeddingGenerator.GenerateAsync(userInput, cancellationToken: cancellationToken);
            var relevantChunks = await knowledgeStore.SearchAsync(
                query: userInput,
                top: 5,
                cancellationToken: cancellationToken);

            if (!relevantChunks.Any())
            {
                // Clean up temporary chunks if any 
                return new ChatAnswer("I cannot find the answer in the provided ERP documentation.");
            }

            // Build the context prompt
            var context = string.Join("\n\n", relevantChunks.Select(c => c.Text));
            var systemPrompt = """
                You are an ERP Knowledge assistant. Answer the user's question using only the provided context.
                If the answer cannot be generated solely from the context, respond with:
                "I cannot find the answer in the provided ERP documentation."
                Do not hallucinate or use external knowledge.
                Context:
                """ + context;

            var chatOptions = new ChatOptions
            {
                Instructions = systemPrompt
            };

            var response = await chatClient.GetResponseAsync(new ChatMessage(ChatRole.User, userInput), chatOptions, cancellationToken: cancellationToken);
            //var response = chatClient.GetStreamingResponseAsync(new ChatMessage(ChatRole.User, userInput), chatOptions, cancellationToken: cancellationToken);

            // Clean up temporary chunks (if we added them)
            // In Production, you would remove them from the store or use a separate temporary collection.
            // For simplicity, we skip cleanup here

            return new ChatAnswer(response.Messages.ToString());
        }

        private static IEnumerable<string> SplitTextIntoChunks(string text, int chunkSize)
        {
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i += chunkSize)
                yield return string.Join(" ", words.Skip(i).Take(chunkSize));
        }
    }
}
