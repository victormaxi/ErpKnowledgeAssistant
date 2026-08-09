using ErpKnowledgeAssistant.Application.Interfaces;
using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace ErpKnowledgeAssistant.Infrastructure.Scraping
{
    public class HtmlAgilityPackScraper : IErpScraper
    {
        private readonly HttpClient _httpClient;

        public HtmlAgilityPackScraper(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<IEnumerable<string>> ScrapeTextAsync(string url, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // Remove script and style tags
            var nodesToRemove = doc.DocumentNode.SelectNodes("//script|//style");
            if (nodesToRemove is not null)
                foreach (var node in nodesToRemove)
                    node.Remove();

            var text = doc.DocumentNode.InnerText;
            // Clean up whitespace
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
            var paragraphs = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p));

            return paragraphs;
        }
    }
}
