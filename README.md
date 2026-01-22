# Microservices Solution - .NET 8

Solução baseada em microsserviços utilizando Clean Architecture, SOLID e DDD.

## 🏗️ Arquitetura

A solução é composta por 4 microsserviços principais:

### 1. **Identity.API**
- Gerenciamento de autenticação e autorização
- Implementação de JWT (JSON Web Tokens)
- Gestão de usuários

### 2. **Property.API**
- Gerenciamento de propriedades/imóveis
- Persistência com PostgreSQL via Entity Framework Core
- Operações CRUD completas

### 3. **Telemetry.API**
- Coleta e envio de dados de telemetria
- Producer de mensagens para RabbitMQ via MassTransit
- Eventos de domínio

### 4. **Analysis.Worker**
- Worker (Background Service)
- Consumer de mensagens via MassTransit
- Processamento assíncrono de análises

## 📋 Tecnologias Utilizadas

- **.NET 8**
- **Clean Architecture** (Domain, Application, Infrastructure, API)
- **DDD** (Domain-Driven Design)
- **SOLID Principles**
- **MassTransit** (Abstração de mensageria)
- **RabbitMQ** (Message Broker)
- **PostgreSQL** (Banco de dados)
- **Entity Framework Core** (ORM)
- **OpenTelemetry** (Métricas e observabilidade)
- **JWT** (Autenticação)
- **Prometheus** (Métricas)
- **Docker & Docker Compose**

## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK
- Docker e Docker Compose

### Passos

1. **Clone o repositório**
```bash
git clone <repository-url>
cd Microservices
```

2. **Inicie a infraestrutura com Docker Compose**
```bash
docker-compose up -d
```

Isso irá iniciar:
- RabbitMQ (porta 5672, Management UI na porta 15672)
- PostgreSQL (porta 5432)
- Prometheus (porta 9090)

3. **Restaure os pacotes NuGet**
```bash
dotnet restore
```

4. **Execute as migrações do banco de dados**
```bash
cd src/Services/Property/Property.API
dotnet ef database update
```

5. **Execute os serviços**

Em terminais separados:

```bash
# Identity.API
cd src/Services/Identity/Identity.API
dotnet run

# Property.API
cd src/Services/Property/Property.API
dotnet run

# Telemetry.API
cd src/Services/Telemetry/Telemetry.API
dotnet run

# Analysis.Worker
cd src/Services/Analysis/Analysis.Worker
dotnet run
```

## 📦 Estrutura de Pastas

```
Microservices/
├── src/
│   ├── Services/
│   │   ├── Identity/
│   │   │   ├── Identity.Domain/
│   │   │   ├── Identity.Application/
│   │   │   ├── Identity.Infrastructure/
│   │   │   └── Identity.API/
│   │   ├── Property/
│   │   │   ├── Property.Domain/
│   │   │   ├── Property.Application/
│   │   │   ├── Property.Infrastructure/
│   │   │   └── Property.API/
│   │   ├── Telemetry/
│   │   │   ├── Telemetry.Domain/
│   │   │   ├── Telemetry.Application/
│   │   │   ├── Telemetry.Infrastructure/
│   │   │   └── Telemetry.API/
│   │   └── Analysis/
│   │       ├── Analysis.Domain/
│   │       ├── Analysis.Application/
│   │       ├── Analysis.Infrastructure/
│   │       └── Analysis.Worker/
│   └── Shared/
│       └── Shared.Common/
├── docker-compose.yml
└── Microservices.sln
```

## 🔑 Endpoints Principais

### Identity.API (porta 5001)
- POST `/api/auth/register` - Registrar usuário
- POST `/api/auth/login` - Login
- POST `/api/auth/refresh` - Refresh token

### Property.API (porta 5002)
- GET `/api/properties` - Listar propriedades
- GET `/api/properties/{id}` - Obter propriedade
- POST `/api/properties` - Criar propriedade
- PUT `/api/properties/{id}` - Atualizar propriedade
- DELETE `/api/properties/{id}` - Deletar propriedade

### Telemetry.API (porta 5003)
- POST `/api/telemetry/events` - Enviar evento de telemetria

## 📊 Monitoramento

- **RabbitMQ Management**: http://localhost:15672 (user: guest, password: guest)
- **Prometheus**: http://localhost:9090

## 🧪 Testes

```bash
dotnet test
```

## 📄 Licença

Este projeto está sob a licença MIT.
