# InvoicePro — Small-Business GST Invoicing & Receivables System

**InvoicePro** is a production-style .NET 10 (LTS) small-business invoicing, GST tax calculation (CGST, SGST, IGST), partial payment tracking, and receivables ageing platform. It evolves cleanly from a **Modular MVC Monolith (M1)** into **Microservices behind an Ocelot API Gateway (M2)**, automated **GitHub Actions CI/CD with Azure Key Vault & App Configuration (M3)**, and an **Agentic AI Assistant via MCP & Microsoft Foundry (M4)**.

---

## Architecture Diagrams

### 1. System Evolution (M1 Monolith → M2 Microservices)

```mermaid
flowchart TB
    subgraph M1["M1: Modular Monolith"]
        WEB1["InvoicePro.Web (MVC + Razor + Bootstrap 5 + JS Constants)"]
        APP1["InvoicePro.Application (Services, DTOs, Validators)"]
        DOM1["InvoicePro.Domain (Entities, Enums, Events)"]
        INF1["InvoicePro.Infrastructure (EF Core, SQL Server, CSV, Views/SP/Trigger)"]
        WEB1 --> APP1
        APP1 --> DOM1
        APP1 --> INF1
    end

    subgraph M2["M2-M4: Microservices + Gateway + Cloud + AI"]
        WEB2["InvoicePro.Web (MVC Client)"]
        GW["Ocelot API Gateway (JWT + Security Headers + Role Routing)"]
        CS["CustomerService.API"]
        IS["InvoiceService.API"]
        PS["PaymentService.API"]
        CDB[("CustomerDb")]
        IDB[("InvoiceDb")]
        PDB[("PaymentDb")]
        REDIS[("Redis Cache")]
        BUS["Message Bus (RabbitMQ / Azure Service Bus)"]
        FUNC["InvoicePro.Functions (Timer + Durable Reminder Orchestration)"]
        MCP["MCP Server + RAG Knowledge Base"]
        AGENT["Microsoft Foundry Agent"]

        WEB2 --> GW
        GW --> CS
        GW --> IS
        GW --> PS
        CS --> CDB
        IS --> IDB
        IS --> REDIS
        PS --> PDB
        IS -- "InvoiceOverdueEvent" --> BUS
        BUS --> FUNC
        AGENT --> MCP
        MCP --> GW
    end
```

### 2. CI/CD Pipeline (M3)

```mermaid
flowchart LR
    DEV["Feature Branch + PR Review"] --> CI["GitHub Actions CI: Restore -> Build -> xUnit Tests -> Docker Build"]
    CI --> ACR["Push Images to ACR / GHCR"]
    ACR --> DEVENV["Deploy to Development (OIDC + Key Vault + App Config)"]
    DEVENV --> APPROVE["Manual Approval Gate (GitHub Environment: production)"]
    APPROVE --> PROD["Deploy to Production + Health Check"]
```

---

## Project Structure

```text
InvoicePro/
├── .env.example                         # Centralized environment & API key template
├── .gitignore
├── InvoicePro.sln                       # Solution file
├── src/
│   ├── BuildingBlocks/
│   │   ├── InvoicePro.Common/           # Shared Constants, BaseEntity, Result<T>, MoneyHelper, Exceptions
│   │   ├── InvoicePro.Security/         # JWT config, Role/Policy constants, SecurityHeadersMiddleware
│   │   └── InvoicePro.Messaging/        # Integration events, IEventBus, RabbitMQ & Azure Service Bus
│   ├── Monolith/                        # M1 Clean Architecture Layers
│   │   ├── InvoicePro.Domain/           # Entities, Enums, Domain Events, Repository Interfaces
│   │   ├── InvoicePro.Application/      # Services, DTOs, Validators, Interfaces
│   │   └── InvoicePro.Infrastructure/   # AppDbContext, Migrations, Repositories, CSV I/O, Seeders
│   ├── Presentation/
│   │   └── InvoicePro.Web/              # ASP.NET Core MVC (Controllers, Views, Filters, JS Constants)
│   ├── Gateway/
│   │   └── InvoicePro.Gateway/          # M2 Ocelot API Gateway
│   ├── Services/                        # M2 Microservices (CustomerService, InvoiceService, PaymentService)
│   └── Functions/
│       └── InvoicePro.Functions/        # M2 Timer Trigger + Durable Functions
├── tests/
│   ├── InvoicePro.Application.Tests/    # M1 xUnit + Moq (10+ service tests)
│   ├── CustomerService.Tests/           # M2 Service tests
│   ├── InvoiceService.Tests/            # M2 Service tests
│   └── PaymentService.Tests/            # M2 Service tests
├── database/                            # SQL Views, Stored Procedures, Triggers, Init scripts
├── ai/                                  # M4 MCP Server, Foundry Agent, RAG Knowledge Base
├── deployment/                          # Dockerfiles, docker-compose.yml, Azure Bicep/ARM
├── postman/                             # InvoicePro.postman_collection.json
├── .github/workflows/                   # ci.yml, deploy-dev.yml, deploy-prod.yml
└── docs/                                # architecture.md, database-design.md, responsible-ai.md
```

---

## Milestone Requirements Coverage

| Milestone | Key Deliverables |
| :--- | :--- |
| **M1: Full-Stack MVC** | Razor views, layouts, partials, Tag Helpers; 6+ entities (`Customer`, `Product`, `TaxRate`, `ProductTaxRate` M:N, `Invoice`, `InvoiceLine`, `Payment`) with EF Core Code First on SQL Server; Repository + Service + DI (SOLID); Data Annotations + custom `GstinAttribute` + `IValidatableObject` + `[Remote]` validation; custom/attribute routes + route constraint; Session/Cookies + custom Action Filter; AJAX search; SQL View (`vw_ReceivablesAgeing`), Stored Procedure (`sp_GetCustomerLedgerSummary`), Trigger (`tr_Invoice_AuditLog`), Indexes; Generics, LINQ, Delegates/Events, Exception Handling, CSV I/O; 10+ xUnit + Moq tests. |
| **M2: Microservices & Cloud** | 3 independent Web APIs (`CustomerService`, `InvoiceService`, `PaymentService`) with separate DBs; Ocelot API Gateway; MVC consuming via Gateway; JWT with 3 roles (`BusinessOwner`, `Accountant`, `Customer`), input validation, output encoding, security headers; `InvoiceOverdueEvent` via Service Bus (RabbitMQ local); Redis product catalogue cache; Timer-triggered Azure Function + Durable Function reminder workflow; Dockerfiles, ACR/GHCR, APIM config, Postman collection. |
| **M3: Automated Deployments** | GitHub branch protection, feature branches, PR reviews; GitHub Actions CI/CD (restore → build → test → Docker build → push → Dev → manual approval → Prod); OIDC auth; Azure Key Vault for secrets; Azure App Configuration + Feature Flag (`EnableOnlinePaymentLinks`). |
| **M4: Copilot & Agentic AI** | GitHub Copilot usage evidence; RAG assistant grounded on project policies/manuals/FAQs; MCP Server exposing `get_overdue_invoices`, `get_top_debtors`, `get_customer_balance`, `draft_payment_reminder`; Microsoft Foundry agent with explicit user confirmation before sending reminders; Responsible AI documentation. |

---

## Prerequisites

* **.NET 10 SDK (LTS)** — [Download .NET](https://dotnet.microsoft.com/download)
* **Docker Desktop** — For SQL Server 2022 Developer, Redis, and RabbitMQ
* **Azure Functions Core Tools v4** *(M2)* — For running Functions & Durable Functions locally
* **Node.js 22+ / Python 3.12+** *(M4)* — For MCP Server / AI tooling

---

## Local Setup & Run Instructions

### 1. Configure Environment Variables
Copy `.env.example` to `.env` at the repository root and update passwords/keys:
```bash
cp .env.example .env
```
> **Security Note:** Never commit `.env` or hardcode API keys/connection strings in source files. All configuration is bound via strongly-typed `IOptions<T>` classes (and `.NET User Secrets` / Azure Key Vault).

### 2. Start Local Infrastructure (SQL Server, Redis, RabbitMQ)
```bash
docker compose -f deployment/docker-compose.yml --env-file .env up -d
```
Verify containers are healthy:
```bash
docker ps
```

### 3. Build, Migrate & Run (M1 Monolith)
*(Available once Module 01–02 are implemented)*
```bash
dotnet restore
dotnet build
dotnet ef database update --project src/Monolith/InvoicePro.Infrastructure --startup-project src/Presentation/InvoicePro.Web
dotnet test
dotnet run --project src/Presentation/InvoicePro.Web
```

### 4. Run Microservices & Gateway (M2)
*(Available once Module 10–14 are implemented)*
```bash
docker compose -f deployment/docker-compose.yml --env-file .env up --build
```
Or run locally via `dotnet run` for `CustomerService.API`, `InvoiceService.API`, `PaymentService.API`, `InvoicePro.Gateway`, `InvoicePro.Web`, and `func start` in `src/Functions/InvoicePro.Functions`.

### 5. Azure Deployment Path (Optional / Free-Tier Friendly)
* **Secrets:** Stored in Azure Key Vault, accessed via Managed Identity / GitHub OIDC.
* **Config & Flags:** Stored in Azure App Configuration (`EnableOnlinePaymentLinks`).
* **Local Free Alternatives:** SQL Server Docker, Redis Docker, RabbitMQ Docker, `.NET User Secrets`, and Azure Functions Core Tools allow 100% local verification without incurring cloud charges.
