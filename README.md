🧠 ERP Knowledge Assistant – RAG Backend
A production‑ready Retrieval‑Augmented Generation (RAG) service built with .NET 10, C# 14, and the official Microsoft.Extensions.AI & Microsoft.Extensions.VectorData ecosystems. This solution acts as an intelligent ERP knowledge base helper, answering user prompts strictly from indexed documentation and optionally uploaded documents – never hallucinating.

✨ Key Features
Clean Architecture – Domain, Application, Infrastructure, and API layers with clear separation of concerns.

Two‑phase RAG Pipeline

/api/knowledge/ingest-url – scrapes & indexes ERP docs from a given URL.

/api/chat/ask – accepts a user question and an optional uploaded document, retrieves the most relevant context, and generates answers solely from that context.

Strict Guardrails – System prompt forces the LLM to answer only from the provided retrieved chunks; otherwise, it responds: "I cannot find the answer in the provided ERP documentation."

Cutting‑edge AI Stack

Microsoft.Extensions.AI – unified chat & embedding abstractions.

Microsoft.Extensions.VectorData – vector store abstraction with Azure AI Search connector.

Azure.Identity – passwordless authentication (DefaultAzureCredential).

Modern .NET 10 – primary constructors, collection expressions, minimal APIs, and more.

🏗️ Architecture Overview
text
Domain         → Pure enterprise logic, records, domain exceptions (no external deps).  
Application    → Use cases (IngestUrl, AskQuestion), interfaces (IKnowledgeStore, IDocumentParser, IErpScraper).  
Infrastructure → Concrete implementations using Azure OpenAI, Azure AI Search, Document Intelligence, HTML scraping.  
API            → ASP.NET Core Minimal API endpoints with Swagger/OpenAPI support.
⚙️ Tech Stack
.NET 10 / C# 14

Azure OpenAI – chat (e.g., gpt-4o-mini) + embeddings (text-embedding-3-small)

Azure AI Search – vector index for semantic retrieval

Azure AI Document Intelligence – PDF/Office document parsing

HtmlAgilityPack – web scraping

Swashbuckle – API documentation

🚀 Getting Started
Clone & restore

bash
git clone <repo-url>
dotnet restore
Add required NuGet packages (see infrastructure project)

Microsoft.Extensions.AI (preview)

CommunityToolkit.VectorData.AzureAISearch (preview)

Azure.Identity, Azure.Search.Documents, etc.

Configure appsettings.json with your Azure resource endpoints and deployment names.

Run

bash
dotnet run --project ErpKnowledgeAssistant.Api
Test – Swagger UI available at /swagger.

📁 Repository Structure
text
ErpKnowledgeAssistant/
├── Domain/                     # Entities, ValueObjects, Exceptions
├── Application/                # Use cases, DTOs, interfaces
├── Infrastructure/             # AI clients, vector store, parsers, scraper
├── Api/                        # Minimal API endpoints & Program.cs
└── README.md
🛡️ License
MIT
