using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Domain.Exceptions
{
    public class KnowledgeRetrievalException : Exception
    {
        public KnowledgeRetrievalException(string message, Exception? inner = null): base(message, inner)
        {
            
        }
    }
}
