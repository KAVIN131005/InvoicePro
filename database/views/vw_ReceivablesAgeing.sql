CREATE OR ALTER VIEW dbo.vw_ReceivablesAgeing
AS
SELECT
    c.Id AS CustomerId,
    c.Name AS CustomerName,
    c.Email AS Email,
    COUNT(i.Id) AS OpenInvoicesCount,
    CAST(ISNULL(SUM(CASE WHEN DATEDIFF(DAY, i.DueDate, GETUTCDATE()) <= 0 THEN i.BalanceDue ELSE 0 END), 0) AS DECIMAL(18,2)) AS CurrentDue,
    CAST(ISNULL(SUM(CASE WHEN DATEDIFF(DAY, i.DueDate, GETUTCDATE()) BETWEEN 1 AND 30 THEN i.BalanceDue ELSE 0 END), 0) AS DECIMAL(18,2)) AS Days1To30,
    CAST(ISNULL(SUM(CASE WHEN DATEDIFF(DAY, i.DueDate, GETUTCDATE()) BETWEEN 31 AND 60 THEN i.BalanceDue ELSE 0 END), 0) AS DECIMAL(18,2)) AS Days31To60,
    CAST(ISNULL(SUM(CASE WHEN DATEDIFF(DAY, i.DueDate, GETUTCDATE()) BETWEEN 61 AND 90 THEN i.BalanceDue ELSE 0 END), 0) AS DECIMAL(18,2)) AS Days61To90,
    CAST(ISNULL(SUM(CASE WHEN DATEDIFF(DAY, i.DueDate, GETUTCDATE()) > 90 THEN i.BalanceDue ELSE 0 END), 0) AS DECIMAL(18,2)) AS Over90Days,
    CAST(ISNULL(SUM(i.BalanceDue), 0) AS DECIMAL(18,2)) AS TotalOutstanding
FROM dbo.Customers c
INNER JOIN dbo.Invoices i ON c.Id = i.CustomerId
WHERE i.BalanceDue > 0
  AND i.Status NOT IN (3, 5) -- Exclude Paid (3) and Cancelled (5)
GROUP BY c.Id, c.Name, c.Email;
GO
