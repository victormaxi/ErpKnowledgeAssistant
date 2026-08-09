using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Domain.Entities
{
    public record ErpKnowledgeChunk
        (
        string Id,
        string Text,
        string SourceUrl,
        string DocumentName,
        IReadOnlyList<float> Embedding
        );
    
}
