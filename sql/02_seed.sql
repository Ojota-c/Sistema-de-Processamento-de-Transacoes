/* ============================================================================
   Valori - Sistema de Processamento de Transacoes
   Script 02 - Seed (dados de teste)
   Pre-requisito: executar 01_schema.sql antes.
   Idempotente..: so insere o que ainda nao existe (seguro reexecutar).
   ----------------------------------------------------------------------------
   Dados de referencia do enunciado (ver CLAUDE.md, secao 4.3):
     - Merchant M001, AnticipationFee = 0.0150
     - Taxa M001 / credito / Visa = 0.0230
     - M001 / debito / Visa: SEM taxa cadastrada (proposital) -> NetValue = 0 (D2)
   M002 e taxas extras existem apenas para enriquecer os testes de listagem/filtros.
   ============================================================================ */

USE ValoriTransactions;
GO

/* --- Merchants ------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Merchants WHERE MerchantId = 'M001')
    INSERT INTO dbo.Merchants (MerchantId, Name, AnticipationFee)
    VALUES ('M001', N'Loja Exemplo Um', 0.0150);

IF NOT EXISTS (SELECT 1 FROM dbo.Merchants WHERE MerchantId = 'M002')
    INSERT INTO dbo.Merchants (MerchantId, Name, AnticipationFee)
    VALUES ('M002', N'Loja Exemplo Dois', 0.0200);
GO

/* --- MerchantFees ----------------------------------------------------------
   Combinacao (MerchantId, PaymentMethod, Brand) e unica.
   Observacao: M001/debito/Visa e deixado DE FORA de proposito (caso D2).
   -------------------------------------------------------------------------- */
;WITH Fees (MerchantId, PaymentMethod, Brand, Fee) AS (
    SELECT * FROM (VALUES
        ('M001', 'credito', 'Visa',       CAST(0.0230 AS DECIMAL(5,4))),
        ('M001', 'credito', 'Mastercard', 0.0250),
        ('M001', 'credito', 'Elo',        0.0280),
        ('M001', 'debito',  'Mastercard', 0.0150),
        ('M001', 'debito',  'Elo',        0.0170),
        -- ('M001','debito','Visa', ...) -> PROPOSITALMENTE AUSENTE (D2)
        ('M002', 'credito', 'Visa',       0.0210),
        ('M002', 'credito', 'Mastercard', 0.0240),
        ('M002', 'debito',  'Visa',       0.0110)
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

/* --- Conferencia rapida ---------------------------------------------------- */
SELECT 'Merchants'    AS Tabela, COUNT(*) AS Linhas FROM dbo.Merchants
UNION ALL
SELECT 'MerchantFees' AS Tabela, COUNT(*)           FROM dbo.MerchantFees;
GO

PRINT 'Seed aplicado com sucesso.';
GO
