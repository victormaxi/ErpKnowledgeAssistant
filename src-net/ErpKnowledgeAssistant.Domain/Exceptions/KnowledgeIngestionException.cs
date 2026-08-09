using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Domain.Exceptions
{
    public class KnowledgeIngestionException : Exception
    {
        public KnowledgeIngestionException(string message, Exception? inner = null): base(message, inner) { }
    }
}
