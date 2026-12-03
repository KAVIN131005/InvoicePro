CREATE OR ALTER TRIGGER dbo.tr_Invoice_AuditLog
ON dbo.Invoices
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.InvoiceAuditLogs (InvoiceId, InvoiceNumber, ActionType, OldStatus, NewStatus, GrandTotal, BalanceDue, ChangedAtUtc)
    SELECT
        ins.Id,
        ins.InvoiceNumber,
        CASE WHEN del.Id IS NULL THEN 'INSERT' ELSE 'UPDATE' END,
        ISNULL(CAST(del.Status AS NVARCHAR(30)), 'NONE'),
        CAST(ins.Status AS NVARCHAR(30)),
        ins.GrandTotal,
        ins.BalanceDue,
        GETUTCDATE()
    FROM inserted ins
    LEFT JOIN deleted del ON ins.Id = del.Id;
END
GO
