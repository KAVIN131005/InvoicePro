CREATE OR ALTER PROCEDURE dbo.sp_GetCustomerLedgerSummary
    @CustomerId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.Id AS CustomerId,
        c.Name AS CustomerName,
        COUNT(i.Id) AS TotalInvoices,
        CAST(ISNULL(SUM(i.GrandTotal), 0) AS DECIMAL(18,2)) AS TotalBilled,
        CAST(ISNULL(SUM(i.AmountPaid), 0) AS DECIMAL(18,2)) AS TotalPaid,
        CAST(ISNULL(SUM(i.BalanceDue), 0) AS DECIMAL(18,2)) AS OutstandingBalance
    FROM dbo.Customers c
    LEFT JOIN dbo.Invoices i ON c.Id = i.CustomerId AND i.Status <> 5
    WHERE c.Id = @CustomerId
    GROUP BY c.Id, c.Name;
END
GO
