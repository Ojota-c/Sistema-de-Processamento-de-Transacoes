# Banco de dados — instalação e execução dos scripts

Guia rápido para criar o schema e os dados de teste do **Sistema de Processamento de Transações** em uma instância local de **SQL Server**.

> Ordem de execução obrigatória: **`01_schema.sql`** → **`02_seed.sql`**.
> Ambos os scripts são **idempotentes/seguros de reexecutar**: o schema recria as tabelas do zero e o seed só insere o que ainda não existe.

---

## 1. Pré-requisitos (escolha uma opção)

| Opção | Quando usar | Instância padrão |
|---|---|---|
| **SQL Server Express LocalDB** (recomendado p/ este teste) | Já vem com o Visual Studio; mais leve | `(localdb)\MSSQLLocalDB` |
| **SQL Server Express / Developer** | Instância "de verdade" já instalada | `localhost` ou `.\SQLEXPRESS` |

Instaladores oficiais (gratuitos):
- **LocalDB**: incluído no "SQL Server Express" — <https://www.microsoft.com/sql-server/sql-server-downloads> (opção *Express* → *Download Media* → *LocalDB*), ou via instalador do Visual Studio (workload "Armazenamento e processamento de dados").
- **Azure Data Studio** ou **SSMS** (clientes gráficos, opcionais): <https://learn.microsoft.com/sql/tools/>.

O projeto usa por padrão a instância **`(localdb)\MSSQLLocalDB`** e o banco **`ValoriTransactions`** (sem usuário/senha — autenticação Windows). Para usar outra instância, ajuste a connection string (ver seção 4).

---

## 2. Executar via linha de comando (`sqlcmd`)

A partir da **raiz do repositório**:

```powershell
# 1) Garante que a instância LocalDB está no ar (só na primeira vez)
SqlLocalDB start MSSQLLocalDB

# 2) Cria o schema e, em seguida, o seed
sqlcmd -S "(localdb)\MSSQLLocalDB" -i sql\01_schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i sql\02_seed.sql
```

> Usando uma instância nomeada, troque o parâmetro `-S`, por exemplo:
> `sqlcmd -S ".\SQLEXPRESS" -i sql\01_schema.sql`

Saída esperada do seed (conferência):

```
Tabela        Linhas
------------- ------
Merchants          2
MerchantFees       8
```

---

## 3. Executar via interface gráfica (SSMS / Azure Data Studio)

1. Conecte-se à instância (ex.: `(localdb)\MSSQLLocalDB`).
2. Abra e execute **`sql/01_schema.sql`** (F5).
3. Abra e execute **`sql/02_seed.sql`** (F5).

---

## 4. Connection string usada pela API

O padrão (definido em `appsettings.json` na Etapa 2) será:

```
Server=(localdb)\MSSQLLocalDB;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;
```

Para apontar para outra instância **sem alterar o código/repo**, sobrescreva por:

- **User Secrets** (desenvolvimento):
  ```powershell
  dotnet user-secrets set "ConnectionStrings:Default" "Server=SEU_SERVIDOR;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;" --project src/Valori.Transactions.Api
  ```
- **Variável de ambiente**:
  ```powershell
  $env:ConnectionStrings__Default = "Server=SEU_SERVIDOR;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;"
  ```

---

## 5. O que os scripts criam

- **`Merchants`** — estabelecimentos (`MerchantId` PK, `Name`, `AnticipationFee`).
- **`MerchantFees`** — taxa por `(MerchantId, PaymentMethod, Brand)` com **UNIQUE** nessa combinação; FK → `Merchants`.
- **`ProcessedTransactions`** — transações processadas (valores em **centavos inteiros**); FK → `Merchants`.

Dados de teste principais (seed): merchant **M001** com `AnticipationFee = 0.0150` e taxa **crédito/Visa = 0.0230**. A combinação **M001/débito/Visa é deixada sem taxa de propósito**, para exercitar o caso `NetValue = 0` (decisão **D2** do `CLAUDE.md`).
