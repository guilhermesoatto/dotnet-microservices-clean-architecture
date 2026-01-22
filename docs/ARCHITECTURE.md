# Arquitetura da Solução

## Visão Geral

Esta solução implementa uma arquitetura de microsserviços usando .NET 8, seguindo os princípios de Clean Architecture, SOLID e Domain-Driven Design (DDD).

## Estrutura de Camadas

Cada microsserviço segue a estrutura de Clean Architecture com 4 camadas:

### 1. Domain (Camada de Domínio)
- **Responsabilidade**: Contém as regras de negócio fundamentais
- **Conteúdo**:
  - Entidades (Entities)
  - Agregados (Aggregate Roots)
  - Objetos de Valor (Value Objects)
  - Interfaces de Repositórios
  - Eventos de Domínio
- **Dependências**: Nenhuma (camada mais interna)

### 2. Application (Camada de Aplicação)
- **Responsabilidade**: Orquestra o fluxo de dados e implementa casos de uso
- **Conteúdo**:
  - Commands e Queries (CQRS)
  - Handlers (MediatR)
  - DTOs (Data Transfer Objects)
  - Validators (FluentValidation)
  - Interfaces de Serviços
- **Dependências**: Domain

### 3. Infrastructure (Camada de Infraestrutura)
- **Responsabilidade**: Implementa detalhes técnicos e acesso a recursos externos
- **Conteúdo**:
  - DbContext (Entity Framework Core)
  - Implementações de Repositórios
  - Serviços externos
  - Configurações de MassTransit
- **Dependências**: Domain, Application

### 4. API/Worker (Camada de Apresentação)
- **Responsabilidade**: Expõe funcionalidades através de endpoints ou processa mensagens
- **Conteúdo**:
  - Controllers (APIs)
  - Background Services (Workers)
  - Configuração de DI
  - Middleware
- **Dependências**: Application, Infrastructure

## Microsserviços

### Identity.API
- **Porta**: 5001
- **Responsabilidade**: Autenticação e autorização
- **Tecnologias**:
  - JWT para tokens de acesso
  - PBKDF2 para hash de senhas
  - Refresh tokens para renovação
- **Banco de Dados**: PostgreSQL (identitydb)

### Property.API
- **Porta**: 5002
- **Responsabilidade**: Gerenciamento de propriedades/imóveis
- **Tecnologias**:
  - Entity Framework Core
  - Value Objects para endereços
  - Enums para tipos e status
- **Banco de Dados**: PostgreSQL (propertydb)
- **Autenticação**: JWT Bearer

### Telemetry.API
- **Porta**: 5003
- **Responsabilidade**: Coleta de eventos de telemetria
- **Tecnologias**:
  - MassTransit para publicação de mensagens
  - RabbitMQ como message broker
- **Banco de Dados**: PostgreSQL (telemetrydb)
- **Pattern**: Producer (Event-Driven)

### Analysis.Worker
- **Tipo**: Background Service
- **Responsabilidade**: Processamento assíncrono de eventos de telemetria
- **Tecnologias**:
  - MassTransit Consumer
  - RabbitMQ para consumo de mensagens
- **Banco de Dados**: PostgreSQL (analysisdb)
- **Pattern**: Consumer (Event-Driven)

## Princípios Aplicados

### SOLID

1. **Single Responsibility Principle (SRP)**
   - Cada classe tem uma única responsabilidade
   - Separação clara entre camadas

2. **Open/Closed Principle (OCP)**
   - Interfaces permitem extensibilidade
   - Dependency Injection facilita substituição

3. **Liskov Substitution Principle (LSP)**
   - Implementações podem ser substituídas por suas interfaces
   - Herança usada corretamente em Entity/AggregateRoot

4. **Interface Segregation Principle (ISP)**
   - Interfaces específicas e focadas
   - Nenhuma interface "gorda"

5. **Dependency Inversion Principle (DIP)**
   - Camadas dependem de abstrações
   - Inversão de controle via DI

### DDD (Domain-Driven Design)

1. **Aggregate Roots**
   - User, PropertyEntity, TelemetryEvent, AnalysisResult

2. **Value Objects**
   - Address (Property domain)

3. **Domain Events**
   - Interface IDomainEvent para comunicação entre agregados

4. **Repositories**
   - Abstrações na camada de domínio
   - Implementações na infraestrutura

5. **Ubiquitous Language**
   - Nomenclatura consistente refletindo o domínio

## Padrões de Design

### CQRS (Command Query Responsibility Segregation)
- Commands para operações de escrita
- Queries para operações de leitura
- Separação clara de responsabilidades

### Repository Pattern
- Abstração de acesso a dados
- Facilita testes unitários
- Desacoplamento da persistência

### Unit of Work
- Gerenciamento de transações
- Consistência de dados

### Mediator Pattern (MediatR)
- Desacoplamento entre Controllers e Handlers
- Pipeline de comportamentos (validação, logging)

### Event-Driven Architecture
- Comunicação assíncrona via mensageria
- Producer (Telemetry.API) e Consumer (Analysis.Worker)
- Escalabilidade e resiliência

## Infraestrutura

### PostgreSQL
- Banco de dados relacional
- 4 databases isolados por serviço

### RabbitMQ
- Message broker para comunicação assíncrona
- Exchange/Queue configurados via MassTransit

### OpenTelemetry
- Métricas de performance
- Rastreamento distribuído
- Exportação para Prometheus

### Prometheus
- Coleta de métricas
- Monitoramento de performance

### Grafana (opcional)
- Visualização de métricas
- Dashboards customizáveis

## Fluxo de Dados

```
1. Cliente → Identity.API → JWT Token
2. Cliente + JWT → Property.API → CRUD de propriedades
3. Cliente → Telemetry.API → Evento salvo + Publicado no RabbitMQ
4. RabbitMQ → Analysis.Worker → Processa evento → Salva resultado
```

## Escalabilidade

- **Horizontal**: Múltiplas instâncias de cada serviço
- **Vertical**: Recursos dedicados por serviço
- **Message Queue**: Buffer para picos de carga
- **Database per Service**: Isolamento de dados

## Resiliência

- **Retry Policies**: MassTransit configurado para retentativas
- **Circuit Breaker**: Pode ser adicionado com Polly
- **Health Checks**: Endpoints de saúde
- **Database Migrations**: Versionamento de schema
