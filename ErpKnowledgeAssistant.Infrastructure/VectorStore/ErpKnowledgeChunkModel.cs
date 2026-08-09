using Microsoft.Extensions.VectorData;
using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Infrastructure.VectorStore
{
    public class ErpKnowledgeChunkModel
    {
        [VectorStoreKey]
        public required string Id { get; set;  }

        [VectorStoreData]
        public required string Text { get; set; }
        [VectorStoreData]
        public required string SourceUrl { get; set; }

        [VectorStoreData]
        public required string DocumentName { get; set;  }

        [VectorStoreVector(1536)]
        public required ReadOnlyMemory<float> Embedding { get; set; }
    }
}
