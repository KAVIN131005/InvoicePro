# Responsible AI Controls — InvoicePro Assistant (M4)

## 1. Data Visibility & Least Privilege
* The Microsoft Foundry Agent accesses InvoicePro data **only** through the authenticated Ocelot API Gateway via MCP tools (`get_overdue_invoices`, `get_top_debtors`, `draft_payment_reminder`).
* **Allowed Data:** Invoice numbers, customer business names, due dates, outstanding balances, and company invoicing policies (`ai/knowledge-base/invoicing-policies.md`).
* **Restricted Data:** The agent **never** has access to database connection strings, JWT signing keys, payment gateway API keys, user password hashes, or credit card/bank credentials.

## 2. Human-in-the-Loop (Mandatory User Confirmation)
* **Read & Draft:** Retrieving top debtors, listing overdue invoices, and drafting polite payment reminders are read-only/non-destructive actions.
* **Send Reminder (`send_payment_reminder`):** Sending external emails or notifications to customers is gated by `confirmed: true`. If the user has not explicitly confirmed the drafted message and recipient, the MCP server blocks execution and returns `BLOCKED_CONFIRMATION_REQUIRED`.

## 3. Grounding & Transparency
* Policy answers are grounded in `ai/knowledge-base/invoicing-policies.md`.
* Monetary figures are never estimated or hallucinated; they are always fetched from the live `InvoiceService` API.
