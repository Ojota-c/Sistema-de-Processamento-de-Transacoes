# Sistema de Processamento de Transações

Serviço HTTP (API REST) em **.NET 8** que recebe uma transação bruta de um estabelecimento (*merchant*), calcula o **valor líquido** a repassar — aplicando a taxa da bandeira/método e, quando aplicável, a taxa de antecipação — e **persiste** o resultado. Também permite **listar** as transações já processadas, com filtros opcionais.

Valores monetários trafegam e são armazenados em **centavos inteiros** (ex.: R$ 10,00 = `1000`), e todo cálculo intermediário é feito em `decimal` para garantir precisão financeira.

---

## Sumário

- [Stack e arquitetura](#stack-e-arquitetura)
- [Pré-requisitos](#pré-requisitos)
- [1. Configuração do banco de dados](#1-configuração-do-banco-de-dados)
- [2. Configuração da connection string](#2-configuração-da-connection-string)
- [3. Como executar](#3-como-executar)
- [Endpoints](#endpoints)
- [Decisões e interpretações](#decisões-e-interpretações)
- [Testes](#testes)
- [Observações finais](#observações-finais)

---

## Stack e arquitetura

| Item | Tecnologia |
|---|---|
| Linguagem / Runtime | .NET 8 (C#) |
| API | ASP.NET Core Web API (controllers) |
| ORM | Entity Framework Core 8 — **sem migrations**; o schema é criado por script SQL e mapeado via Fluent API |
| Banco de dados | SQL Server (Developer / Express / LocalDB) |
| Validação | FluentValidation |
| Testes | xUnit |
| Documentação da API | Swagger / OpenAPI |

O projeto adota **Clean Architecture**, com a regra de dependência apontando sempre **para dentro** (as camadas externas conhecem as internas, nunca o contrário):

```
Api  ──▶  Application  ──▶  Domain
 │                            ▲
 └──▶  Infrastructure  ───────┘
```

- **Domain** — núcleo do sistema. Entidades, enums e a regra de cálculo (`NetValueCalculator`). Não depende de nada.
- **Application** — casos de uso, DTOs, validação e as **interfaces** (contratos) de repositório. Depende apenas do Domain.
- **Infrastructure** — implementação de persistência com EF Core (DbContext, mapeamentos e repositórios). Implementa as interfaces da Application.
- **Api** — controllers, middleware de erros, injeção de dependências e Swagger. Apenas orquestra; não contém regra de negócio.

### Estrutura de pastas

```
/
├── README.md
├── .gitignore
├── .editorconfig
├── Valori.Transactions.sln
├── sql/
│   ├── 01_schema.sql              # DDL das tabelas (executar primeiro)
│   ├── 02_seed.sql                # dados de teste (executar depois)
│   └── README.md                  # guia de instalação/execução do banco
├── docs/
│   └── requests.http              # exemplos de chamadas aos endpoints
├── src/
│   ├── Valori.Transactions.Domain/          # entidades, enums, NetValueCalculator
│   ├── Valori.Transactions.Application/     # casos de uso, DTOs, validação, contratos
│   ├── Valori.Transactions.Infrastructure/  # EF Core, DbContext, mapeamentos, repositórios
│   └── Valori.Transactions.Api/             # controllers, middleware, DI, Swagger
└── tests/
    └── Valori.Transactions.UnitTests/       # testes de unidade (xUnit)
```

---

## Pré-requisitos

- **.NET SDK 8.0** ou superior. Os projetos fixam `net8.0`; um SDK mais recente (ex.: 9/10) compila `net8.0` normalmente.
- Uma instância de **SQL Server**: Developer, Express ou **LocalDB** (esta última acompanha o Visual Studio e é a mais simples para rodar localmente).
- Opcional: **SSMS** ou **Azure Data Studio** (para rodar os scripts SQL) e uma extensão *REST Client* (ex.: no VS Code) para usar o `docs/requests.http`.

Verifique o SDK com:

```bash
dotnet --version
```

---

## 1. Configuração do banco de dados

O schema **não** é criado por migrations do EF Core. Ele é criado pelos scripts em `sql/`, e o EF apenas **mapeia** as tabelas já existentes.

Execute os scripts **nesta ordem**:

1. `sql/01_schema.sql` — cria o banco `ValoriTransactions` e as tabelas (`Merchants`, `MerchantFees`, `ProcessedTransactions`).
2. `sql/02_seed.sql` — insere os dados de teste (merchants `M001`, `M002`, `M003` e as taxas).

Ambos os scripts são **seguros para reexecutar**: o schema recria as tabelas do zero e o seed só insere o que ainda não existe.

**Via `sqlcmd`** (a partir da raiz do repositório):

```bash
# Ajuste o -S para a sua instância (ex.: (localdb)\MSSQLLocalDB, localhost, .\SQLEXPRESS)
sqlcmd -S "(localdb)\MSSQLLocalDB" -i sql/01_schema.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i sql/02_seed.sql
```

**Via SSMS / Azure Data Studio:** conecte-se à instância, abra cada arquivo e execute — primeiro `01_schema.sql`, depois `02_seed.sql`.

> Detalhes adicionais de instalação do SQL Server estão em [`sql/README.md`](sql/README.md).

---

## 2. Configuração da connection string

**Nenhum segredo é versionado.** O `appsettings.json` já traz um default de **LocalDB** com autenticação integrada do Windows (sem usuário/senha), suficiente para rodar logo após o clone:

```
Server=(localdb)\MSSQLLocalDB;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;
```

Se o seu SQL Server for outra instância, **sobrescreva** a connection string `Default` sem alterar o código, de uma destas formas:

**Opção A — User Secrets (recomendado em desenvolvimento):**

```bash
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;" --project src/Valori.Transactions.Api
```

**Opção B — Variável de ambiente `ConnectionStrings__Default`:**

```bash
# PowerShell
$env:ConnectionStrings__Default = "Server=localhost;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;"

# Bash
export ConnectionStrings__Default="Server=localhost;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;"
```

Exemplos prontos de connection string:

| Cenário | Connection string |
|---|---|
| **LocalDB** (default do projeto) | `Server=(localdb)\MSSQLLocalDB;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;` |
| **Instância local** (`localhost`) | `Server=localhost;Database=ValoriTransactions;Trusted_Connection=True;TrustServerCertificate=True;` |

---

## 3. Como executar

Com o banco criado e a connection string configurada:

```bash
dotnet restore
dotnet run --project src/Valori.Transactions.Api
```

- **Swagger (UI da API):** <http://localhost:5043/swagger>
- **Health check:** `GET` <http://localhost:5043/health> → `200 OK` com `{ "status": "ok" }`

> A porta padrão do perfil `http` é **5043**. Há também um perfil `https` (`dotnet run --project src/Valori.Transactions.Api --launch-profile https`), que sobe em `https://localhost:7047`.

Fluxo completo do zero: **clonar → rodar `sql/01_schema.sql` e `sql/02_seed.sql` → (se necessário) ajustar a connection string → `dotnet run`**.

---

## Endpoints

Exemplos prontos de todas as chamadas estão em [`docs/requests.http`](docs/requests.http).

### POST `/transactions/process`

Processa uma transação, calcula o valor líquido e persiste o resultado.

**Request** (`application/json`):

```json
{
  "nsu": "NSU001",
  "merchantId": "M001",
  "paymentDate": "2026-07-20T10:00:00Z",
  "paymentMethod": "credito",
  "brand": "Visa",
  "value": 10000,
  "isAnticipated": false
}
```

**Response — `201 Created`:**

```json
{
  "id": 1,
  "publicId": "123e4567-e89b-12d3-a456-426614174000",
  "nsu": "NSU001",
  "merchantId": "M001",
  "paymentDate": "2026-07-20T10:00:00Z",
  "paymentMethod": "credito",
  "brand": "Visa",
  "originalValue": 10000,
  "netValue": 9770,
  "isAnticipated": false,
  "processedAt": "2026-07-20T13:00:00Z"
}
```

Cada transação recebe um `publicId` — um identificador público único (UUID) gerado pelo servidor. O header `Location` aponta para a consulta que localiza a transação criada (ex.: `/transactions?merchantId=M001&nsu=NSU001`).

**Status codes:**

| Código | Quando |
|---|---|
| `201 Created` | Transação processada e persistida. |
| `400 Bad Request` | Falha de validação (corpo em `ValidationProblemDetails`). |
| `404 Not Found` | `merchantId` informado não existe (corpo em `ProblemDetails`). |
| `409 Conflict` | Colisão do identificador público único (UUID) da transação (corpo em `ProblemDetails`). |

### GET `/transactions`

Lista as transações processadas. Aceita os filtros **opcionais** e **combináveis** `merchantId` e `nsu`.

```
GET /transactions
GET /transactions?merchantId=M001
GET /transactions?merchantId=M001&nsu=NSU001
```

**Response — `200 OK`:** array de transações (mesmo formato do objeto de resposta do POST). Sem resultados, retorna `[]`.

```json
[
  {
    "id": 1,
    "publicId": "123e4567-e89b-12d3-a456-426614174000",
    "nsu": "NSU001",
    "merchantId": "M001",
    "paymentDate": "2026-07-20T10:00:00Z",
    "paymentMethod": "credito",
    "brand": "Visa",
    "originalValue": 10000,
    "netValue": 9770,
    "isAnticipated": false,
    "processedAt": "2026-07-20T13:00:00Z"
  }
]
```

Erros inesperados são sempre retornados em formato **ProblemDetails (RFC 7807)**, sem vazar detalhes internos (stack trace).

---

## Regra de cálculo

O valor líquido é obtido descontando, do valor bruto, a taxa aplicável:

```
valorLiquido = value − arredondar( value × (taxa + taxaAntecipacao) )
```

- `value` — valor bruto em centavos.
- `taxa` — taxa cadastrada para a combinação **(merchant + método + bandeira)**.
- `taxaAntecipacao` — taxa de antecipação do merchant, somada **apenas** quando `isAnticipated = true`.

Exemplos de referência (merchant `M001`, `taxaAntecipacao = 0,0150`, taxa crédito/Visa = `0,0230`):

| Entrada | Cálculo | `netValue` |
|---|---|---|
| crédito/Visa, `value=10000`, `isAnticipated=false` | 10000 − arred(10000 × 0,0230) = 10000 − 230 | **9770** |
| crédito/Visa, `value=10000`, `isAnticipated=true` | 10000 − arred(10000 × (0,0230 + 0,0150)) = 10000 − 380 | **9620** |
| débito/Visa (sem taxa cadastrada) | não há taxa para a combinação | **0** |

---

## Decisões e interpretações

Pontos em que o enunciado deixava margem para interpretação e como foram resolvidos:

| # | Situação | Decisão |
|---|---|---|
| 1 | Cálculo fracionário, mas `netValue` é inteiro (centavos) | O **desconto** é calculado em `decimal` e arredondado para inteiro com `MidpointRounding.AwayFromZero`; então `netValue = value − descontoArredondado`. Mantém desconto e líquido inteiros e consistentes. |
| 2 | Merchant existe, mas **não há taxa** para (método + bandeira) | `netValue = 0` e a transação **é persistida** mesmo assim. |
| 3 | `merchantId` **não existe** | Retorna **404 Not Found** e **não** persiste (não há como obter a taxa de antecipação nem satisfazer a integridade referencial). |
| 4 | `isAnticipated = true`, porém sem taxa base da combinação | Prevalece a decisão 2: `netValue = 0`. A taxa de antecipação só entra quando existe taxa base. |
| 5 | `paymentMethod` / `brand` fora do domínio | **400 Bad Request**. Valores válidos: método `credito`/`debito`; bandeira `Visa`/`Mastercard`/`Elo`. |
| 6 | Diferenças de caixa (maiúsc./minúsc.) na entrada | A entrada é aceita **case-insensitive** e normalizada para a forma canônica (`credito`, `Visa`, etc.) antes de gravar. |
| 7 | `value` menor ou igual a zero | **400 Bad Request** — deve ser um inteiro positivo em centavos. |
| 8 | Momento do processamento (`processedAt`) | Definido pela aplicação como `DateTime.UtcNow` (UTC). O banco mantém um `DEFAULT` apenas como fallback, mas o valor sempre é enviado explicitamente. |
| 9 | Datas (`paymentDate` / `processedAt`) | Tratadas e armazenadas em **UTC**. Na escrita, `paymentDate` é normalizada para UTC (sem fuso na entrada, assume-se UTC — sem deslocar a hora). Na leitura, as datas voltam marcadas como UTC, garantindo que o JSON seja emitido em **ISO 8601 com sufixo `Z`** de forma consistente em POST e GET. |
| 10 | NSU duplicado | **Permitido** — o schema não impõe unicidade de `nsu` (vários NSUs para o mesmo merchant são normais no domínio de pagamentos). A unicidade fica no `publicId`. Idempotência por `nsu` não é requisito. |
| 11 | GET sem filtros / sem resultados | Sem filtros, retorna todas as transações. Sem resultados, retorna **`200 OK`** com array vazio `[]`. Os filtros `merchantId` e `nsu` combinam com **E lógico (AND)**. |

---

## Testes

Testes de unidade em xUnit cobrindo a regra de cálculo (incluindo os casos de borda e o arredondamento), a validação de entrada e o caso de uso de processamento com repositórios em memória:

```bash
dotnet test
```

---

## Observações finais

- **Identificador público (UUID):** cada transação recebe um `publicId` único — um UUID no formato 8-4-4-4-12 (ex.: `123e4567-e89b-12d3-a456-426614174000`), **gerado pelo servidor**. A coluna é `UNIQUE` no banco; uma tentativa (teórica) de duplicar o UUID resulta em **409 Conflict**. O `nsu`, ao contrário, **pode se repetir** — a unicidade é garantida pelo `publicId`, não pelo `nsu`.
- **Sem autenticação:** conforme o escopo do desafio, a API não exige autenticação.
- **Dinheiro em centavos:** todos os valores monetários (`value`, `originalValue`, `netValue`) são inteiros em **centavos**; as taxas são frações decimais (ex.: `0.0230` = 2,30%). Cálculos usam `decimal` — nunca `double`/`float`.
- **Sem segredos no repositório:** o `appsettings.json` contém apenas um default de LocalDB (sem credenciais). Qualquer connection string com usuário/senha deve ser fornecida via User Secrets ou variável de ambiente.
