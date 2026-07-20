/* ============================================================================
   Valori - Sistema de Processamento de Transacoes
   Script 02 - Seed (dados de teste)
   Pre-requisito: executar 01_schema.sql antes.
   Idempotente..: so insere o que ainda nao existe (seguro reexecutar).
   ----------------------------------------------------------------------------
   ATENCAO (caso de borda D2): o M001 NAO tem NENHUMA taxa de debito. Isso e
   proposital e e o caso de teste "debito sem taxa cadastrada" -> NetValue = 0.
   Nunca adicionar taxas de debito para o M001.
   ============================================================================ */

USE ValoriTransactions;
GO

/* --- Merchants (3) --------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Merchants WHERE MerchantId = 'M001')
    INSERT INTO dbo.Merchants (MerchantId, Name, AnticipationFee)
    VALUES ('M001', 'Padaria Central', 0.0150);

IF NOT EXISTS (SELECT 1 FROM dbo.Merchants WHERE MerchantId = 'M002')
    INSERT INTO dbo.Merchants (MerchantId, Name, AnticipationFee)
    VALUES ('M002', 'Farmácia São João', 0.0200);

IF NOT EXISTS (SELECT 1 FROM dbo.Merchants WHERE MerchantId = 'M003')
    INSERT INTO dbo.Merchants (MerchantId, Name, AnticipationFee)
    VALUES ('M003', 'Posto Estrela', 0.0100);
GO

/* --- MerchantFees (10 linhas EXATAS) ---------------------------------------
   Combinacao (MerchantId, PaymentMethod, Brand) e unica.
   M001: taxas APENAS para credito (Visa/Mastercard/Elo). Sem debito (D2).
   -------------------------------------------------------------------------- */
;WITH Fees (MerchantId, PaymentMethod, Brand, Fee) AS (
    SELECT * FROM (VALUES
        ('M001', 'credito', 'Visa',       CAST(0.0230 AS DECIMAL(5,4))),
        ('M001', 'credito', 'Mastercard', 0.0240),
        ('M001', 'credito', 'Elo',        0.0260),
        ('M002', 'credito', 'Visa',       0.0210),
        ('M002', 'credito', 'Mastercard', 0.0220),
        ('M002', 'debito',  'Visa',       0.0110),
        ('M002', 'debito',  'Mastercard', 0.0120),
        ('M003', 'credito', 'Visa',       0.0200),
        ('M003', 'debito',  'Visa',       0.0100),
        ('M003', 'debito',  'Elo',        0.0130)
    ) AS v(MerchantId, PaymentMethod, Brand, Fee)
)
INSERT INTO dbo.MerchantFees (MerchantId, PaymentMethod, Brand, Fee)
SELECT f.MerchantId, f.PaymentMethod, f.Brand, f.Fee
FROM Fees f
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.MerchantFees mf
    WHERE mf.MerchantId    = f.MerchantId
      AND mf.PaymentMethod = f.PaymentMethod
      AND mf.Brand         = f.Brand
);
GO

/* --- Conferencia ----------------------------------------------------------- */
SELECT 'Merchants (esperado 3)'            AS Verificacao, COUNT(*) AS Valor FROM dbo.Merchants
UNION ALL
SELECT 'MerchantFees (esperado 10)'        AS Verificacao, COUNT(*)         FROM dbo.MerchantFees
UNION ALL
SELECT 'M001 taxas DEBITO (esperado 0=D2)' AS Verificacao, COUNT(*)         FROM dbo.MerchantFees
    WHERE MerchantId = 'M001' AND PaymentMethod = 'debito';
GO

PRINT 'Seed aplicado com sucesso.';
GO
