/* ============================================================================
   Valori - Sistema de Processamento de Transacoes
   Script 01 - Schema (DDL)
   SGBD.......: SQL Server (compativel com LocalDB / Express / Developer)
   Ordem......: 01_schema.sql  ->  02_seed.sql
   Reexecucao.: seguro (recria as tabelas do zero).
   ----------------------------------------------------------------------------
   Convencoes do projeto (ver CLAUDE.md):
   - Dinheiro em CENTAVOS INTEIROS (INT): OriginalValue e NetValue.
   - Taxas como fracao decimal (DECIMAL(5,4)): ex.: 0.0230 = 2,30%.
   - ProcessedAt e definido no codigo (DateTime.UtcNow) -> SEM DEFAULT (decisao D8).
   - Busca de taxa usa a collation padrao (case-insensitive) do SQL Server (D6).
   ============================================================================ */

IF DB_ID('ValoriTransactions') IS NULL
BEGIN
    CREATE DATABASE ValoriTransactions;
END
GO

USE ValoriTransactions;
GO

/* Remove objetos existentes na ordem correta de dependencias (FKs) ---------- */
IF OBJECT_ID('dbo.ProcessedTransactions', 'U') IS NOT NULL DROP TABLE dbo.ProcessedTransactions;
IF OBJECT_ID('dbo.MerchantFees', 'U')        IS NOT NULL DROP TABLE dbo.MerchantFees;
IF OBJECT_ID('dbo.Merchants', 'U')           IS NOT NULL DROP TABLE dbo.Merchants;
GO

/* ----------------------------------------------------------------------------
   Merchants - estabelecimentos.
   AnticipationFee: taxa de antecipacao (fracao), aplicada so se IsAnticipated=1.
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.Merchants
(
    MerchantId       VARCHAR(50)   NOT NULL,
    Name             NVARCHAR(200) NOT NULL,
    AnticipationFee  DECIMAL(5,4)  NOT NULL,
    CONSTRAINT PK_Merchants PRIMARY KEY (MerchantId),
    CONSTRAINT CK_Merchants_AnticipationFee CHECK (AnticipationFee >= 0)
);
GO

/* ----------------------------------------------------------------------------
   MerchantFees - taxa por (Merchant, Metodo, Bandeira).
   UNIQUE(MerchantId, PaymentMethod, Brand): no maximo uma taxa por combinacao.
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.MerchantFees
(
    Id             INT           NOT NULL IDENTITY(1,1),
    MerchantId     VARCHAR(50)   NOT NULL,
    PaymentMethod  VARCHAR(20)   NOT NULL,   -- 'credito' | 'debito'
    Brand          VARCHAR(20)   NOT NULL,   -- 'Visa' | 'Mastercard' | 'Elo'
    Fee            DECIMAL(5,4)  NOT NULL,
    CONSTRAINT PK_MerchantFees PRIMARY KEY (Id),
    CONSTRAINT UQ_MerchantFees_Merchant_Method_Brand UNIQUE (MerchantId, PaymentMethod, Brand),
    CONSTRAINT FK_MerchantFees_Merchants FOREIGN KEY (MerchantId) REFERENCES dbo.Merchants (MerchantId),
    CONSTRAINT CK_MerchantFees_Fee CHECK (Fee >= 0)
);
GO

/* ----------------------------------------------------------------------------
   ProcessedTransactions - transacoes ja processadas (resultado persistido).
   OriginalValue/NetValue em centavos inteiros. FK -> Merchants (decisao D3).
   ProcessedAt SEM DEFAULT: gravado pela aplicacao em UTC (decisao D8).
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.ProcessedTransactions
(
    Id             INT          NOT NULL IDENTITY(1,1),
    Nsu            VARCHAR(50)  NOT NULL,
    MerchantId     VARCHAR(50)  NOT NULL,
    PaymentDate    DATETIME2    NOT NULL,
    PaymentMethod  VARCHAR(20)  NOT NULL,
    Brand          VARCHAR(20)  NOT NULL,
    OriginalValue  INT          NOT NULL,
    NetValue       INT          NOT NULL,
    IsAnticipated  BIT          NOT NULL,
    ProcessedAt    DATETIME2    NOT NULL,
    CONSTRAINT PK_ProcessedTransactions PRIMARY KEY (Id),
    CONSTRAINT FK_ProcessedTransactions_Merchants FOREIGN KEY (MerchantId) REFERENCES dbo.Merchants (MerchantId),
    CONSTRAINT CK_ProcessedTransactions_OriginalValue CHECK (OriginalValue > 0),
    CONSTRAINT CK_ProcessedTransactions_NetValue CHECK (NetValue >= 0)
);
GO

/* Indices auxiliares para os filtros do GET /transactions (merchantId, nsu) - */
CREATE INDEX IX_ProcessedTransactions_MerchantId ON dbo.ProcessedTransactions (MerchantId);
CREATE INDEX IX_ProcessedTransactions_Nsu        ON dbo.ProcessedTransactions (Nsu);
GO

PRINT 'Schema criado com sucesso: Merchants, MerchantFees, ProcessedTransactions.';
GO
