# FraudGuard System

FraudGuard is a microservices-based risk analysis platform for transactional fraud detection and account lifecycle management. It combines real-time CDC, message-driven event processing, and distributed service routing to protect payments and account balances across a banking-style architecture.

---

## Table of Contents

- Project Overview
- Key Features
- Technology Stack
- Architecture Approach
- System Architecture Diagram
- Microservices and Responsibilities
- Folder Structure
- Domain and Database Design
- Event Flow
- Design Patterns
- Infrastructure and Deployment
- Requirements
- Local Setup
- Docker
- Kubernetes
- Environment Variables
- Configuration Examples
- API Endpoints
- Authentication & Authorization
- Logging & Monitoring
- Cache Strategy
- CI/CD
- Test Strategy
- Security
- Performance & Scalability
- Contribution
- Versioning
- License
- Future Enhancements
- Troubleshooting
- Contact
- Architecture Decisions

---

## Project Overview

FraudGuard System is designed to detect, analyze, and respond to suspicious transaction behavior in a distributed service environment. It integrates account management, transaction processing, and fraud risk analysis with event-driven CDC.

- Name: **FraudGuard System**
- Purpose: Real-time fraud detection and transaction risk orchestration
- Problem solved: Prevents fraudulent transfers, suspicious balance changes, and high-risk transaction execution

---

## Key Features

- Distributed microservice architecture
- API gateway routing via Ocelot
- Account lifecycle operations
- Transaction creation and status management
- Risk scoring using strategy-based fraud rules
- PostgreSQL CDC via Debezium
- RabbitMQ messaging with Rebus
- Historical transaction persistence in MongoDB
- Redis caching for account queries
- FastEndpoints-based API surface

---

## Technology Stack

- .NET 10
- ASP.NET Core Web API
- FastEndpoints
- Autofac
- Rebus
- RabbitMQ
- PostgreSQL
- MongoDB
- Redis
- Debezium
- Docker
- Ocelot
- Dapper

---

## Architecture Approach

FraudGuard System uses:

- Clean Architecture / layered structure
- Domain-driven design (DDD) across bounded contexts
- Event-driven architecture for CDC and risk analysis
- Command / Query separation via service abstractions
- Message transport via RabbitMQ topic exchange

---

## System Architecture Diagram

```mermaid
flowchart LR
  subgraph Gateway
    A[API Gateway<br/>Ocelot]
  end

  subgraph Services
    B[Account Service]
    C[Transaction Service]
    D[Fraud Risk Analysis Service]
  end

  subgraph Infra
    E[PostgreSQL]
    F[MongoDB]
    G[Redis]
    H[RabbitMQ]
    I[Debezium]
  end

  A -->|HTTP /gateway/account/*| B
  A -->|HTTP /gateway/transaction/*| C
  A -->|HTTP /gateway/analysis/*| D

  C -->|writes| E
  B -->|reads/writes| E
  E -->|logical replication| I
  I -->|CDC events| H
  H -->|topic: postgres.cdc.transactions| D
  D -->|fraud alerts| F
  D -->|cache updates| G
  B -->|cache reads| G
```

---

## Microservices and Responsibilities

| Service | Responsibility |
|---|---|
| API Gateway | Central routing of inbound API traffic via Ocelot |
| Account Service | Account creation, balance credit/debit, status management |
| Transaction Service | Transaction creation, retrieval, status updates |
| Fraud Risk Analysis Service | Consumes CDC events, evaluates fraud strategies, persists alerts |
| PostgreSQL | Source of truth for accounts and transactions |
| Debezium | CDC agent for PostgreSQL transaction changes |
| RabbitMQ | Event bus for CDC payload delivery |
| MongoDB | Fraud alert and historical transaction storage |
| Redis | Distributed cache for account queries |

---

## Folder Structure

```text
FraudGuardSystem/
├── FraudGuard.slnx
├── Docker/
│   └── docker-compose.yml
├── debezium-conf/
│   └── application.properties
├── init-scripts/
│   └── init.sql
└── src/
    ├── FraudGuard.Gateway.API/
    │   ├── appsettings.json
    │   ├── ocelot.json
    │   └── Program.cs
    └── Services/
        ├── AccountService/
        │   ├── FraudGuard.Account.API/
        │   ├── FraudGuard.Account.Application/
        │   ├── FraudGuard.Account.Domain/
        │   └── FraudGuard.Account.Infrastructure/
        ├── TransactionService/
        │   ├── FraudGuard.Transaction.API/
        │   ├── FraudGuard.Transaction.Application/
        │   ├── FraudGuard.Transaction.Domain/
        │   └── FraudGuard.Transaction.Infrastructure/
        └── FraudRiskService/
            ├── FraudGuard.Risk.API/
            ├── FraudGuard.Risk.Application/
            ├── FraudGuard.Risk.Domain/
            └── FraudGuard.Risk.Infrastructure/
```

---

## Domain and Database Design

### PostgreSQL schema

- `accounts`
  - `id`, `account_number`, `balance`, `currency`, `status`, timestamps
- `transactions`
  - `id`, `sender_account_id`, `receiver_account_id`, `amount`, `currency`, `client_ip_address`, `status`, timestamps

### Domain Concepts

- Bounded Contexts
  - Account
  - Transaction
  - Fraud Risk Analysis
- Aggregates
  - `Account`
  - `Transaction`
  - `FraudAlert` / historical transaction document
- Domain Event
  - `TransactionCreatedEvent`

### Database flow

- Transaction service persists to PostgreSQL
- Debezium streams `transactions` changes to RabbitMQ
- Risk service consumes CDC payload and triggers analysis

---

## Event Flow

```mermaid
sequenceDiagram
  participant App as Client
  participant Gateway as API Gateway
  participant TxSvc as Transaction Service
  participant Postgres as PostgreSQL
  participant Debezium as Debezium
  participant RabbitMQ as RabbitMQ
  participant RiskSvc as Risk Analysis Service
  participant AccountSvc as Account Service
  participant Mongo as MongoDB

  App->>Gateway: PUT /gateway/transaction/new
  Gateway->>TxSvc: /transaction/new
  TxSvc->>Postgres: insert transaction
  Postgres->>Debezium: logical replication event
  Debezium->>RabbitMQ: publish CDC message
  RabbitMQ->>RiskSvc: deliver `postgres.cdc.transactions.queue`
  RiskSvc->>RiskSvc: evaluate fraud strategies
  RiskSvc->>Mongo: insert fraud alert/historical transaction
  RiskSvc->>AccountSvc: PATCH /account/debit/{id}
  RiskSvc->>AccountSvc: PATCH /account/credit/{id}
  RiskSvc->>TxSvc: PATCH /transaction/status/{id}
```

### Event-driven details

- Topic exchange: `postgres.cdc.transactions`
- Queue: `postgres.cdc.transactions.queue`
- Message payload: `DebeziumPayload<TransactionPayload>`
- Supported operation: `DebeziumOperationType.Create`
- Risk scoring triggers additional callbacks and persistence

---

## Design Patterns

- Repository
- Strategy
- Observer
- Decorator
- Dependency Injection (Autofac)
- Module registration
- Command / Query separation

---

## Infrastructure and Deployment

### Containers

- `fraud-guard-postgres`
- `fraud-guard-rabbitmq`
- `fraud-guard-debezium`
- `fraud-guard-mongodb`
- `fraud-guard-redis`
- `fraud-guard-redis-insight`
- `fraud-guard-api-gateway`
- `fraud-guard-account-service`
- `fraud-guard-transaction-service`
- `fraud-guard-risk-analysis-service`

---

## Requirements

- macOS / Linux / Windows
- Docker
- .NET 10 SDK
- Docker Compose
- Git

---

## Local Setup

1. Clone repository.
2. Navigate to root:
   ```bash
   cd /Users/kemalkarahan/Projects/FraudGuardSystem
   ```
3. Build solution:
   ```bash
   dotnet build FraudGuard.slnx
   ```

---

## Docker

### Run with Docker Compose

```bash
docker compose -f src/Docker/docker-compose.yml up --build
```

### Local service ports

- API Gateway: `5098`
- Account Service: `5006`
- Transaction Service: `5027`
- Risk Service: `5280`
- PostgreSQL: `5432`
- RabbitMQ: `5672`
- RabbitMQ Management: `15672`
- MongoDB: `27017`
- Redis: `6379`
- RedisInsight: `5540`

### docker-compose snippet

```yaml
version: "3.8"
services:
  postgres:
    image: postgres:latest
    environment:
      POSTGRES_USER: root
      POSTGRES_PASSWORD: sJRCvLV6PDujoQocnsQxkJY7NRgkcBuD
      POSTGRES_DB: fraudguard_db
    ports:
      - "5432:5432"
    command: ["postgres", "-c", "wal_level=logical", "-c", "max_wal_senders=4", "-c", "max_replication_slots=4"]

  rabbitmq:
    image: rabbitmq:management
    environment:
      - RABBITMQ_DEFAULT_USER=guest
      - RABBITMQ_DEFAULT_PASS=guest
    ports:
      - "5672:5672"
      - "15672:15672"

  debezium-server:
    image: debezium/server:2.7.3.Final
    depends_on:
      - postgres
      - rabbitmq

  api-gateway:
    build:
      context: ../../
      dockerfile: src/FraudGuard.Gateway.API/Dockerfile
    ports:
      - "5098:80"
```

---

## Kubernetes

### Example C4 container diagram

```mermaid
flowchart TB
  subgraph Cluster
    GW[API Gateway Pod]
    AC[Account Service Pod]
    TX[Transaction Service Pod]
    RK[Risk Service Pod]
    PG[PostgreSQL StatefulSet]
    MQ[RabbitMQ StatefulSet]
    DB[MongoDB StatefulSet]
    RD[Redis Deployment]
  end
  GW --> AC
  GW --> TX
  GW --> RK
  TX --> PG
  AC --> PG
  PG --> MQ
  MQ --> RK
  RK --> DB
  AC --> RD
  RK --> RD
```

### Example Deployment manifest

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: fraudguard-api-gateway
spec:
  replicas: 1
  selector:
    matchLabels:
      app: fraudguard-api-gateway
  template:
    metadata:
      labels:
        app: fraudguard-api-gateway
    spec:
      containers:
        - name: gateway
          image: fraudguardsystem/api-gateway:latest
          ports:
            - containerPort: 80
```

### Example Service manifest

```yaml
apiVersion: v1
kind: Service
metadata:
  name: fraudguard-account-service
spec:
  selector:
    app: fraudguard-account-service
  ports:
    - port: 80
      targetPort: 80
```

### Example ConfigMap

```yaml
apiVersion: v1
kind: ConfigMap
metadata:
  name: fraudguard-config
data:
  Ocelot__GlobalConfiguration__BaseUrl: "https://api-gateway.example.com"
```

### Example Secret

```yaml
apiVersion: v1
kind: Secret
metadata:
  name: fraudguard-secrets
type: Opaque
data:
  POSTGRES_PASSWORD: c0VyZXF1aXJlc2VjcmV0
```

### Example Ingress

```yaml
apiVersion: networking.k8s.io/v1
kind: Ingress
metadata:
  name: fraudguard-ingress
spec:
  rules:
    - host: api.fraudguard.local
      http:
        paths:
          - path: /
            pathType: Prefix
            backend:
              service:
                name: fraudguard-api-gateway
                port:
                  number: 80
```

---

## Environment Variables

- `ASPNETCORE_ENVIRONMENT`
- `POSTGRES_USER`
- `POSTGRES_PASSWORD`
- `POSTGRES_DB`
- `MONGO_INITDB_ROOT_USERNAME`
- `MONGO_INITDB_ROOT_PASSWORD`
- `MONGO_INITDB_DATABASE`
- `REDIS_ARGS`
- `RABBITMQ_DEFAULT_USER`
- `RABBITMQ_DEFAULT_PASS`

---

## Configuration Examples

### Ocelot Gateway

ocelot.json

- Proxies:
  - `/gateway/account/*`
  - `/gateway/transaction/*`
  - `/gateway/analysis/*`

### Debezium config

application.properties

- PostgreSQL CDC source
- RabbitMQ sink
- Topic prefix `postgres.cdc`
- Table routing for `public.transactions`

### PostgreSQL init script

init.sql

- Defines account and transaction enums
- Creates referential integrity
- Enables `REPLICA IDENTITY FULL`

---

## API Endpoints

### Account API

- `PUT /gateway/account/new`
- `PATCH /gateway/account/credit/{id}`
- `PATCH /gateway/account/debit/{id}`
- `PATCH /gateway/account/status/{id}`
- `GET /gateway/account/{id}`
- `GET /gateway/account/list`

### Transaction API

- `PUT /gateway/transaction/new`
- `PATCH /gateway/transaction/status/{id}`
- `GET /gateway/transaction/{id}`
- `GET /gateway/transaction/list`

### Fraud Analysis API

- `GET /gateway/analysis/{transactionId}`
- `GET /gateway/analysis/list`
- `PATCH /gateway/analysis/status/{transactionId}`

### Sample request

```bash
curl -X PUT "http://localhost:5098/gateway/transaction/new" \
  -H "Content-Type: application/json" \
  -d '{
    "senderAccountId": "00000000-0000-0000-0000-000000000001",
    "receiverAccountId": "00000000-0000-0000-0000-000000000002",
    "amount": 1250.00,
    "currency": "USD",
    "clientIpAddress": "192.168.1.100"
  }'
```

---

## Authentication & Authorization

- The current implementation allows anonymous access on all API endpoints.
- Production deployments should add:
  - OAuth2 / OpenID Connect
  - JWT bearer authentication
  - RBAC / scope-based authorization

---

## Logging & Monitoring

- The repository includes default ASP.NET Core logging configuration.
- No centralized telemetry / tracing solution exists in current sources.
- Recommended production observability:
  - Serilog
  - OpenTelemetry
  - Prometheus / Grafana
  - ELK / EFK stack

---

## Cache Strategy

- Account and risk query data are cached with Redis
- Redis is configured via `StackExchange.Redis`
- Useful for read-heavy account queries and risk alert lookups

---

## CI/CD

- No pipeline definitions are present in the repository
- Recommended approach:
  - GitHub Actions
  - Build and test on .NET 10
  - Docker image build and push
  - Infra validation for Docker Compose / Kubernetes

---

## Test Strategy

- No explicit test projects found in current repository
- Recommended additions:
  - Unit tests for domain services and strategies
  - Integration tests for API and database flows
  - Contract tests for message payload formats
  - End-to-end scenario tests for transaction/fraud lifecycle

---

## Security

- Secrets should be moved from compose files into environment-specific secrets stores
- Use TLS for internal service communication
- Validate user input at the API boundary
- Harden RabbitMQ, PostgreSQL, MongoDB access in production

---

## Performance & Scalability

- Horizontal scaling via container replicas
- Use Redis for caching hot reads
- Offload risk processing using async event consumption
- Use PostgreSQL WAL / Debezium for non-blocking CDC
- `RabbitMQ` topic exchange decouples producers from consumers

---

## Contribution

- Fork the repository
- Create feature branch
- Open pull request with detailed description
- Run local build and smoke tests
- Follow repository conventions for naming and architecture

---

## Versioning

- Target framework: `.NET 10`
- Suggested versioning: Semantic Versioning (`MAJOR.MINOR.PATCH`)

---

## License

- License file is not included in repository
- Add an appropriate open-source license before publishing

---

## Future Enhancements

- Add authentication / authorization
- Introduce health checks and readiness probes
- Enable retry and DLX support for RabbitMQ
- Implement centralized tracing and metrics
- Add automated CI/CD manifests
- Add test projects for coverage

---

## Troubleshooting

- `docker compose` fails: verify Docker Desktop and ports
- CDC events do not arrive: confirm Debezium can connect to PostgreSQL and RabbitMQ
- Risk service subscription issues: check `rebus` topic subscription and `postgres.cdc.transactions.queue`
- Account updates fail: confirm API gateway hostnames and service container names

---

## Contact

For questions, architecture reviews, or contribution proposals, contact the repository maintainer or team owning `FraudGuardSystem`.

---

## Architecture Decisions

- **API Gateway via Ocelot**: centralizes routing and isolates service hostnames.
- **Debezium CDC**: ensures transactional changes are streamed without polling.
- **RabbitMQ topic exchange**: decouples event producers from consumers and supports future multicast.
- **Rebus**: simplifies message handling and integrates with Autofac.
- **Redis caching**: improves read performance for account queries.
- **FastEndpoints**: provides lightweight endpoint registration and validation.
- **DDD / bounded contexts**: keeps account, transaction, and risk business rules separate and maintainable.
- **Docker Compose**: enables reproducible local development across service and infra dependencies.