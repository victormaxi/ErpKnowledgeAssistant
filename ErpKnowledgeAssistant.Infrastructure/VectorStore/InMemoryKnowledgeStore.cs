using ErpKnowledgeAssistant.Application.Interfaces;
using ErpKnowledgeAssistant.Domain.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ErpKnowledgeAssistant.Infrastructure.VectorStore
{
    // Minimal in-memory implementation of IKnowledgeStore used to keep the project buildable
    // and to provide a sensible default during early development.
    public class InMemoryKnowledgeStore : IKnowledgeStore
    {
        private readonly ConcurrentDictionary<string, ErpKnowledgeChunk> _store = new();

        public Task AddChunksAsync(IEnumerable<ErpKnowledgeChunk> chunks, CancellationToken cancellationToken = default)
        {
            foreach (var c in chunks)
            {
                _store[c.Id] = c;
            }

            return Task.CompletedTask;
        }

        public Task<IEnumerable<ErpKnowledgeChunk>> SearchAsync(string query, int top = 5, CancellationToken cancellationToken = default)
        {
            // Very small and naive ranking: return documents that contain the query string in the Text
            // ordered by length (shorter first) as a stable heuristic.
            var results = _store.Values
                .Where(d => d.Text?.IndexOf(query ?? string.Empty, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(d => d.Text?.Length ?? int.MaxValue)
                .Take(top)
                .ToList();

            return Task.FromResult<IEnumerable<ErpKnowledgeChunk>>(results);
        }
    }
}
