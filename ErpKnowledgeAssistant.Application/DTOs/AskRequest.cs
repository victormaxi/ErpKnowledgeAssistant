using System;
using System.Collections.Generic;
using System.Text;

namespace ErpKnowledgeAssistant.Application.DTOs
{
    public record AskRequest
    (
        string USerInput,
        Stream? DocumentStream = null, 
        string? DocumentFIleName = null
    );
}
