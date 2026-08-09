using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Application.Interfaces
{
    public interface IErpScraper
    {
        Task<IEnumerable<string>>ScrapeTextAsync(string url, CancellationToken cancellationToken = default);
    }
}
