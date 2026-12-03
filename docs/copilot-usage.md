# GitHub Copilot & AI-Assisted Engineering Log (M4)

This document records how AI coding assistants (GitHub Copilot / Antigravity) were used across **InvoicePro** while maintaining strict architectural and security standards:

1. **Unit Test Generation (`tests/InvoicePro.Application.Tests/`):**
   * Generated 12 xUnit + Moq service tests covering intra-state CGST/SGST vs. inter-state IGST, historical price/tax snapshot preservation, `InvoiceCreated` event firing, partial/full payments, overpayment prevention, idempotency keys, duplicate email checks, and CSV ledger escaping.
2. **Refactoring & Zero-Duplication (`src/BuildingBlocks/`):**
   * Extracted shared `MoneyHelper`, `GstCalculator`, `Result<T>`, `PagedResult<T>`, `JwtServiceExtensions`, `SecurityHeadersMiddleware`, and `ServiceBusEventBus` into reusable building blocks.
   * Centralized all backend and frontend text/route constants (`UiText.cs`, `app.constants.js`, `api.routes.js`, `ui.messages.js`).
3. **Debugging & Fixes:**
   * Diagnosed and fixed the EF Core + SQL Server trigger conflict (`tr_Invoice_AuditLog` requiring `HasTrigger` in `AppDbContext.OnModelCreating`).
   * Fixed Dark Mode contrast variables and 6-month continuous time-series aggregation for the Dashboard Cashflow Chart.
4. **Documentation:**
   * Generated Mermaid architecture & CI/CD diagrams in `README.md` and Responsible AI guardrails in `docs/responsible-ai.md`.
