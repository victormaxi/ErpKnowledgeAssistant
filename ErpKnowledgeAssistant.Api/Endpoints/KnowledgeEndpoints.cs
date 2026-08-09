using ErpKnowledgeAssistant.Application.DTOs;
using ErpKnowledgeAssistant.Application.Handlers;
using ErpKnowledgeAssistant.Domain.Exceptions;
using Microsoft.AspNetCore.Http;

namespace ErpKnowledgeAssistant.Api.Endpoints
{
    public static class KnowledgeEndpoints
    {
        public static void MapKnowledgeEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api");

            group.MapPost("/knowledge/ingest-url", async (IngestUrlRequest request, IngestUrlCommandHandler handler, CancellationToken ct) =>
            {
                try
                {
                    await handler.HandleAsync(request.Url, ct);
                    return Results.Ok(new { message = "URL ingested successfully." });
                }
                catch (KnowledgeIngestionException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (Exception ex)
                {
                    return Results.Problem(detail: "An unexpected error occurred.", statusCode: 500);
                }
            });

            group.MapPost("/chat/ask", async (IFormFile? document, string userInput, AskQuestionQueryHandler handler, CancellationToken ct) =>
            {
                try
                {
                    Stream? docStream = null;
                    string? docName = null;
                    if (document is not null && document.Length > 0)
                    {
                        docStream = document.OpenReadStream();
                        docName = document.FileName;
                    }

                    var answer = await handler.HandleAsync(userInput, docStream, docName, ct);
                    return Results.Ok(answer);
                }
                catch (KnowledgeRetrievalException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (Exception ex)
                {
                    return Results.Problem(detail: "An unexpected error occurred.", statusCode: 500);
                }
            });
        }
    }
}
