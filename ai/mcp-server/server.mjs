/**
 * InvoicePro MCP Server (JSON-RPC 2.0 over stdio / HTTP)
 * Exposes REST-backed tools: get_overdue_invoices, get_top_debtors, draft_payment_reminder, send_payment_reminder.
 * Reads configuration from environment variables (.env) — never hardcodes API keys.
 */
import http from "node:http";

const GATEWAY_URL = process.env.INVOICEPRO_GATEWAY_URL || "http://localhost:5000";
const JWT_TOKEN = process.env.INVOICEPRO_SERVICE_JWT || "";
const PORT = Number(process.env.MCP_SERVER_PORT || 3001);

async function callGateway(path) {
  const res = await fetch(`${GATEWAY_URL}${path}`, {
    headers: {
      "Authorization": `Bearer ${JWT_TOKEN}`,
      "Accept": "application/json"
    }
  });
  if (!res.ok) {
    throw new Error(`Gateway error ${res.status}: ${await res.text()}`);
  }
  return await res.json();
}

export const MCP_TOOLS = {
  get_overdue_invoices: async () => callGateway("/api/invoices/overdue"),
  get_top_debtors: async ({ limit = 10 } = {}) => callGateway(`/api/invoices/top-debtors?limit=${limit}`),
  draft_payment_reminder: async ({ customerName, invoiceNumber, balanceDue, dueDate }) => ({
    subject: `Friendly Payment Reminder: Invoice ${invoiceNumber}`,
    body: `Dear ${customerName},\n\nThis is a polite reminder that Invoice ${invoiceNumber} (Due: ${dueDate}) has an outstanding balance of ₹${Number(balanceDue).toFixed(2)}.\n\nPlease let us know if you need any assistance.\n\nWarm regards,\nInvoicePro Billing Team`,
    requiresUserConfirmation: true
  }),
  send_payment_reminder: async ({ customerEmail, subject, body, confirmed = false }) => {
    if (!confirmed) {
      return {
        status: "BLOCKED_CONFIRMATION_REQUIRED",
        message: "Explicit user confirmation (confirmed=true) is required before sending any payment reminder."
      };
    }
    return { status: "QUEUED", recipient: customerEmail, subject };
  }
};

const server = http.createServer(async (req, res) => {
  if (req.method === "GET" && req.url === "/tools") {
    res.writeHead(200, { "Content-Type": "application/json" });
    res.end(JSON.stringify({ tools: Object.keys(MCP_TOOLS) }));
    return;
  }

  if (req.method === "POST" && req.url === "/invoke") {
    let body = "";
    req.on("data", chunk => (body += chunk));
    req.on("end", async () => {
      try {
        const { tool, arguments: args } = JSON.parse(body || "{}");
        if (!MCP_TOOLS[tool]) {
          res.writeHead(404, { "Content-Type": "application/json" });
          res.end(JSON.stringify({ error: `Unknown tool: ${tool}` }));
          return;
        }
        const result = await MCP_TOOLS[tool](args);
        res.writeHead(200, { "Content-Type": "application/json" });
        res.end(JSON.stringify({ result }));
      } catch (err) {
        res.writeHead(500, { "Content-Type": "application/json" });
        res.end(JSON.stringify({ error: err.message }));
      }
    });
    return;
  }

  res.writeHead(404);
  res.end();
});

server.listen(PORT, () => {
  console.log(`InvoicePro MCP Server listening on http://localhost:${PORT}`);
});
