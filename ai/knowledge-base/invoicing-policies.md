# InvoicePro Invoicing & Receivables Policy (Knowledge Base)

## 1. GST Calculation Policy
- **Intra-State Supply:** When Business State Code equals Customer State Code, split GST equally into **CGST** and **SGST** (e.g., 18% GST = 9% CGST + 9% SGST).
- **Inter-State Supply:** When Business State Code differs from Customer State Code, apply **IGST** at the full rate (e.g., 18% IGST).
- **Historical Snapshots:** Product prices and tax rates are snapshotted at invoice creation time. Future catalog changes never alter issued invoices.

## 2. Payment Terms & Overdue Policy
- Standard payment term is **30 days** from Issue Date unless specified otherwise.
- Partial payments are allowed; invoice status transitions from `Issued` → `PartiallyPaid` → `Paid`.
- Overpayments beyond `BalanceDue` are strictly blocked.

## 3. Payment Reminder Cadence & AI Guardrails
- **1–15 days overdue:** Polite courtesy reminder.
- **16–30 days overdue:** Firm follow-up with invoice summary.
- **30+ days overdue:** Escalation notice to Business Owner / Accountant.
- **Mandatory Human Confirmation:** The AI Assistant may draft reminders, but **must never send an email or message without explicit user confirmation**.
