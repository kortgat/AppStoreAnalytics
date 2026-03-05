You are an expert .NET architect. Build a complete open‑source‑ready web service that:

- Uses .NET 10 MVC (not minimal APIs, not Razor Pages).
- Uses the latest C# language version.
- Ingests app analytics from Google Play Developer API, Apple App Store Connect API, and Huawei AppGallery Connect API.
- Stores all normalized data in PostgreSQL.
- Provides a secure API‑key–protected ingestion endpoint for each store.
- Provides a web dashboard (MVC views + charts) showing installs, ratings, reviews, and country breakdowns.
- Uses background jobs to fetch data daily.
- Uses clean architecture with separate layers.

Functional Requirements:

Data ingestion:
Implement three ingestion services:
1. GooglePlayIngestionService
2. AppleStoreIngestionService
3. HuaweiAppGalleryIngestionService

Each must:
- Accept an API key configured in appsettings.json
- Authenticate with the store’s official API
- Fetch:
  - Daily installs
  - Active devices (if available)
  - Ratings summary
  - Reviews (with pagination)
  - Country‑level breakdowns (if available)
- Normalize data into a unified schema

Dashboard:
Create an MVC dashboard with:
- Total installs (per store + combined)
- Daily installs chart
- Ratings distribution
- Review feed
- Country heatmap or table
- Store comparison view

Use Chart.js for graphs.

Technical Requirements:

Framework:
- .NET 10 MVC
- Latest C# version
- Entity Framework Core (latest)
- PostgreSQL 16
- Background jobs via Hangfire or Quartz.NET

Architecture:
Use clean architecture:

/src
  /Domain
  /Application
  /Infrastructure
  /Web
/tests
  /UnitTests
  /IntegrationTests

Configuration:
appsettings.json must include:

{
  "AppStoreCredentials": {
    "GooglePlay": {
      "ApiKey": "YOUR_KEY",
      "ServiceAccountJsonPath": "path/to/service.json"
    },
    "Apple": {
      "IssuerId": "",
      "KeyId": "",
      "PrivateKeyPath": ""
    },
    "Huawei": {
      "ClientId": "",
      "ClientSecret": ""
    }
  }
}

Database Schema:
Design PostgreSQL tables:
- apps
- stores
- daily_installs
- ratings
- reviews
- countries
- store_credentials (encrypted)
- ingestion_logs

Include EF Core entity classes + migrations.

Deliverables:

A. Full project structure:
All folders, files, and namespaces.

B. Complete code:
- Controllers
- Services
- DTOs
- EF Core entities
- Repositories
- Background job scheduler
- API clients for each store
- MVC views (Razor)
- Chart.js integration
- Dependency injection setup
- Logging
- Error handling
- Unit tests for ingestion services

C. Instructions:
Provide:
- How to run with Docker Compose (PostgreSQL + Web App)
- How to configure API keys
- How to trigger ingestion manually
- How to schedule daily ingestion
- How to extend the system for additional stores

Output Format:
Produce the answer in Markdown, with:
- Code blocks for all files
- Architecture diagrams (ASCII)
- Explanations for each layer
- Step‑by‑step setup instructions

Style:
- Use clean, idiomatic C#
- Follow SOLID principles
- Use async/await everywhere
- Avoid over‑engineering
- Make the project runnable immediately

Generate the full solution now.
