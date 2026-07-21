/* ============================================================================
   Valori - Sistema de Processamento de Transacoes
   Script 01 - Schema (DDL)
   SGBD.......: SQL Server (compativel com LocalDB / Express / Developer)
   Ordem......: 01_schema.sql  ->  02_seed.sql
   Reexecucao.: seguro (envelope idempotente: recria as tabelas do zero).
   ----------------------------------------------------------------------------
   Observacoes de projeto (aditivas, NAO alteram colunas/tipos/constraints):
   - Envelope idempotente (CREATE DATABASE / USE / DROP TABLE) para reexecucao.
   - Indices auxiliares em MerchantId e Nsu (aceleram os filtros do GET).
   - Dinheiro em CENTAVOS INTEIROS (INT): OriginalValue e NetValue.
   - ProcessedAt tem DEFAULT GETDATE() como FALLBACK; a aplicacao grava o valor
     explicitamente em UTC (DateTime.UtcNow) - decisao D8.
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
   PK = Id (identity). MerchantId e a chave de negocio (UNIQUE) referenciada
   pelas FKs. AnticipationFee: taxa de antecipacao (fracao).
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.Merchants (
    Id              INT           IDENTITY(1,1) PRIMARY KEY,
    MerchantId      VARCHAR(50)   NOT NULL UNIQUE,
    Name            VARCHAR(200)  NOT NULL,
    AnticipationFee DECIMAL(5,4)  NOT NULL,
    CreatedAt       DATETIME2     NOT NULL DEFAULT GETDATE()
);
GO

/* ----------------------------------------------------------------------------
   MerchantFees - taxa por (Merchant, Metodo, Bandeira).
   UNIQUE(MerchantId, PaymentMethod, Brand): no maximo uma taxa por combinacao.
   FK -> Merchants(MerchantId).
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.MerchantFees (
    Id            INT           IDENTITY(1,1) PRIMARY KEY,
    MerchantId    VARCHAR(50)   NOT NULL,
    PaymentMethod VARCHAR(20)   NOT NULL,   -- 'credito' | 'debito'
    Brand         VARCHAR(20)   NOT NULL,   -- 'Visa' | 'Mastercard' | 'Elo'
    Fee           DECIMAL(5,4)  NOT NULL,
    CreatedAt     DATETIME2     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_MerchantFees_Merchant FOREIGN KEY (MerchantId) REFERENCES dbo.Merchants(MerchantId),
    CONSTRAINT UQ_MerchantFees UNIQUE (MerchantId, PaymentMethod, Brand)
);
GO

/* ----------------------------------------------------------------------------
   ProcessedTransactions - transacoes ja processadas (resultado persistido).
   OriginalValue/NetValue em centavos inteiros. FK -> Merchants(MerchantId).
   ProcessedAt: DEFAULT GETDATE() como fallback; app grava UtcNow (D8).
   PublicId: identificador publico UNICO (UUID) gerado pelo servidor.
   Nsu NAO e unico (varios NSUs por merchant sao normais) - a unicidade fica no PublicId.
   ---------------------------------------------------------------------------- */
CREATE TABLE dbo.ProcessedTransactions (
    Id            INT              IDENTITY(1,1) PRIMARY KEY,
    PublicId      UNIQUEIDENTIFIER NOT NULL,
    Nsu           VARCHAR(50)      NOT NULL,
    MerchantId    VARCHAR(50)      NOT NULL,
    PaymentDate   DATETIME2        NOT NULL,
    PaymentMethod VARCHAR(20)      NOT NULL,
    Brand         VARCHAR(20)      NOT NULL,
    OriginalValue INT              NOT NULL,
    NetValue      INT              NOT NULL,
    IsAnticipated BIT              NOT NULL,
    ProcessedAt   DATETIME2        NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_ProcTrans_Merchant FOREIGN KEY (MerchantId) REFERENCES dbo.Merchants(MerchantId),
    CONSTRAINT UQ_ProcessedTransactions_PublicId UNIQUE (PublicId)
);
GO

/* Indices auxiliares para os filtros do GET /transactions (merchantId, nsu) - */
CREATE INDEX IX_ProcessedTransactions_MerchantId ON dbo.ProcessedTransactions (MerchantId);
CREATE INDEX IX_ProcessedTransactions_Nsu        ON dbo.ProcessedTransactions (Nsu);
GO

PRINT 'Schema criado com sucesso: Merchants, MerchantFees, ProcessedTransactions.';
GO
