using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Domain.ValueObjects
{
    public record ChatAnswer
    (
        string Answer,
        string? RetrievedContext = null
    );
}
