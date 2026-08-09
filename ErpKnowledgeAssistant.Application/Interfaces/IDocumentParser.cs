using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Application.Interfaces
{
    public interface IDocumentParser
    {
        Task<IEnumerable<string>> ParseTextAsync(Stream documentStream, string fileName, CancellationToken cancellationToken = default);
    }
}
