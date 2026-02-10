# Bitcoin Lightning Payments Microservice

A .NET 8 Web API microservice for processing Bitcoin payments with Lightning Network integration. Built with a clean layered architecture, PostgreSQL persistence, and double-entry bookkeeping via a transaction ledger.

## Architecture

The service follows a **layered architecture** pattern:

```
Controllers → Services → Repositories → Database (PostgreSQL)
```

| Layer | Responsibility |
|---|---|
| **Controllers** | HTTP request handling, input validation, response formatting |
| **Services** | Business logic, orchestration, domain validation |
| **Repositories** | Data access, Entity Framework Core queries |
| **Models** | Domain entities, enums, DTOs |

### Architecture Diagrams

The repository includes the following architecture diagrams:

- **System Context Diagram** — High-level view of the system and its external interactions
- **Sequence Diagram** — Payment lifecycle from creation through settlement
- **Deployment Diagram** — Infrastructure and container topology
- **Logical Architecture** — Layered component breakdown

## Tech Stack

- **Runtime:** .NET 8 / ASP.NET Core
- **Database:** PostgreSQL 15 with Entity Framework Core 9
- **Lightning Network:** LND via gRPC (`Lnrpc`, `BTCPayServer.Lightning.LND`)
- **Logging:** Serilog
- **API Docs:** Swagger / Swashbuckle
- **Testing:** xUnit, Moq
- **Containerization:** Docker, Docker Compose, VS Code Dev Containers

## Project Structure

```
BitcoinPaymentsMicroservice/
├── .devcontainer/               # VS Code dev container config
│   ├── devcontainer.json
│   ├── docker-compose.yml
│   └── Dockerfile
├── src/
│   └── BitcoinPayments.API/
│       ├── Controllers/
│       │   ├── PaymentsController.cs    # Payment CRUD & settlement
│       │   └── UsersController.cs       # User management
│       ├── Services/
│       │   ├── PaymentService.cs        # Payment creation & lifecycle
│       │   ├── SettlementService.cs     # Balance transfers & ledger entries
│       │   ├── UserService.cs           # User operations
│       │   ├── HistoryService.cs        # Transaction history queries
│       │   └── ValidationService.cs     # Domain validation rules
│       ├── Repositories/
│       │   ├── PaymentRepository.cs
│       │   ├── UserRepository.cs
│       │   ├── LedgerRepository.cs
│       │   └── LightningRepository.cs   # LND integration (WIP)
│       ├── Interfaces/
│       │   ├── IPaymentRepository.cs
│       │   ├── IUserRepository.cs
│       │   ├── ILedgerRepository.cs
│       │   ├── ILightningRepository.cs
│       │   └── IBitcoindRepository.cs
│       ├── Models/
│       │   ├── Payment.cs               # Payment entity & enums
│       │   ├── User.cs                  # User entity with balance
│       │   ├── TransactionLedger.cs     # Double-entry ledger
│       │   ├── Invoice.cs               # Lightning invoice models
│       │   ├── CreatePaymentRequest.cs  # Payment DTO
│       │   └── DBContext.cs             # EF Core context
│       ├── Migrations/
│       ├── Program.cs
│       ├── appsettings.json
│       └── BitcoinPayments.API.http     # API test requests
├── tests/
│   └── BitcoinPayments.Tests/
├── docker-compose.yml
├── Dockerfile
└── BitcoinPaymentsMicroservice.sln
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://docs.docker.com/get-docker/) & Docker Compose
- PostgreSQL 15+ (or use the provided Docker setup)

### Run with Docker Compose

The fastest way to get up and running:

```bash
docker-compose up --build
```

This starts:
- **API** on `http://localhost:5194`
- **PostgreSQL** on `localhost:5434`

Database migrations run automatically on startup.

### Run Locally

1. Start a PostgreSQL instance and update the connection string in `appsettings.Development.json` or set the environment variable:

```bash
export DB_CONNECTION_STRING="Host=localhost;Port=5432;Database=payments;Username=your_user;Password=your_password"
```

2. Restore dependencies and run:

```bash
dotnet restore
dotnet run --project src/BitcoinPayments.API
```

The API will be available at `http://localhost:5145` with Swagger UI at `/swagger`.

### Dev Container (VS Code)

1. Open the project in VS Code
2. When prompted, click **Reopen in Container** (or run `Dev Containers: Reopen in Container` from the command palette)
3. The container includes PostgreSQL, .NET SDK, and all dependencies

## API Endpoints

### Users

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/users` | Create a new user |
| `GET` | `/api/users/{id}` | Get user by ID |
| `PUT` | `/api/users/{id}` | Update user details |
| `GET` | `/api/users/{id}/payments` | Get user's transaction history |

### Payments

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/payments` | Create a new payment |
| `GET` | `/api/payments/{id}` | Get payment by ID |
| `POST` | `/api/payments/{id}/settle` | Settle a pending payment |

### Example: Create a User

```bash
curl -X POST http://localhost:5194/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "username": "alice",
    "email": "alice@example.com",
    "balanceBtc": 0.5
  }'
```

### Example: Create a Payment

```bash
curl -X POST http://localhost:5194/api/payments \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: $(uuidgen)" \
  -d '{
    "fromUserId": "<sender-uuid>",
    "toUserId": "<receiver-uuid>",
    "amountBtc": 0.001
  }'
```

### Example: Settle a Payment

```bash
curl -X POST http://localhost:5194/api/payments/<payment-uuid>/settle
```

## Payment Lifecycle

```
[Create Payment] → Status: Pending
        │
        ▼
[Settle Payment] → Validates sender balance
        │            Debits sender
        │            Credits receiver
        │            Creates ledger entries
        ▼
   Status: Completed
```

1. **Create** — A payment is created in `Pending` status after validating both users exist, the sender has sufficient funds, and the amount is within bounds (0.00001–1 BTC).
2. **Settle** — Settlement transfers funds between user balances and records double-entry ledger entries (debit for sender, credit for receiver).
3. **Failure** — Payments can be marked as failed with a reason (`InsufficientFunds`, `InvalidAmount`, etc.).

### Validation Rules

- Amount must be between **0.00001 BTC** and **1 BTC**
- Maximum precision of **8 decimal places** (satoshi-level)
- Sender must have sufficient balance
- Self-payments are not allowed
- Idempotency key header is required for payment creation

## Domain Models

### Payment

| Field | Type | Description |
|---|---|---|
| `Id` | `Guid` | Unique payment identifier |
| `FromUserId` | `Guid` | Sender's user ID |
| `ToUserId` | `Guid` | Receiver's user ID |
| `AmountBtc` | `decimal` | Payment amount in BTC |
| `Status` | `PaymentStatus` | `Pending`, `Completed`, or `Failed` |
| `LightningPaymentHash` | `string?` | Lightning Network payment hash |
| `TraceId` | `string` | Distributed tracing identifier |
| `CreatedAt` | `DateTime` | Timestamp of creation |
| `SettledAt` | `DateTime?` | Timestamp of settlement |

### Transaction Ledger

Every settlement produces two ledger entries (double-entry bookkeeping):

| Field | Type | Description |
|---|---|---|
| `UserId` | `Guid` | Account holder |
| `PaymentId` | `Guid` | Associated payment |
| `TransactionType` | `TransactionType` | `Credit` or `Debit` |
| `AmountBtc` | `decimal` | Transaction amount |
| `BalanceBefore` | `decimal` | Balance before transaction |
| `BalanceAfter` | `decimal` | Balance after transaction |

## Lightning Network Integration

The service includes interfaces and models for Lightning Network payment processing via LND:

- **`ILightningRepository`** — Pay and decode BOLT-11 invoices
- **`Invoice` / `DecodedInvoice`** — Lightning invoice models
- **`PaymentType` enum** — Supports `Lightning`, `OnChain`, and `Fiat` (internal) payment types

LND configuration is managed via `appsettings.json`:

```json
{
  "Lightning": {
    "LND_API_URL": "https://localhost:8080/",
    "MacaroonFilePath": "/home/lnd/.lnd/data/chain/bitcoin/regtest/admin.macaroon",
    "TlsCertPath": "/home/lnd/.lnd/tls.cert"
  }
}
```

> **Note:** The Lightning repository implementation is currently in progress.

## Database

The service uses **PostgreSQL** with **Entity Framework Core**. The schema includes three tables:

- **Users** — User accounts with BTC balances
- **Payments** — Payment records with status tracking
- **TransactionLedgers** — Immutable audit trail of all balance changes

Migrations are applied automatically on application startup. To manually manage migrations:

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project src/BitcoinPayments.API

# Apply migrations
dotnet ef database update --project src/BitcoinPayments.API
```

## Testing

The project includes an xUnit test project:

```bash
dotnet test
```

## License

This project is for educational and demonstration purposes.
