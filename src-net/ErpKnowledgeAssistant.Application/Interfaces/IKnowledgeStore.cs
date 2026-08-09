using ErpKnowledgeAssistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Application.Interfaces
{
    public interface IKnowledgeStore
    {
        Task AddChunksAsync(IEnumerable<ErpKnowledgeChunk> chunks,  CancellationToken cancellationToken = default);
        Task<IEnumerable<ErpKnowledgeChunk>> SearchAsync(string query,int top = 5, CancellationToken cancellationToken = default);
    }
}
