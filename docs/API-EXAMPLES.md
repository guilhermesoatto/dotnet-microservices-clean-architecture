# Exemplo de uso das APIs

## 1. Registrar um usuário (Identity.API)

```bash
curl -X POST http://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "Password123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

## 2. Login (Identity.API)

```bash
curl -X POST http://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "Password123!"
  }'
```

Resposta:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "refresh_token_here",
  "expiresAt": "2026-01-22T10:00:00Z"
}
```

## 3. Criar uma propriedade (Property.API)

```bash
curl -X POST http://localhost:5002/api/properties \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d '{
    "title": "Beautiful House",
    "description": "A beautiful house in the city center",
    "price": 500000,
    "address": {
      "street": "123 Main St",
      "city": "New York",
      "state": "NY",
      "zipCode": "10001",
      "country": "USA"
    },
    "type": 1,
    "bedrooms": 3,
    "bathrooms": 2,
    "area": 150.5,
    "ownerId": "00000000-0000-0000-0000-000000000000"
  }'
```

## 4. Listar propriedades (Property.API)

```bash
curl -X GET http://localhost:5002/api/properties
```

## 5. Obter uma propriedade específica (Property.API)

```bash
curl -X GET http://localhost:5002/api/properties/{id}
```

## 6. Enviar evento de telemetria (Telemetry.API)

```bash
curl -X POST http://localhost:5003/api/telemetry/events \
  -H "Content-Type: application/json" \
  -d '{
    "eventType": "UserLogin",
    "source": "WebApp",
    "data": "User logged in successfully",
    "metadata": {
      "browser": "Chrome",
      "ip": "192.168.1.1"
    },
    "userId": "00000000-0000-0000-0000-000000000000"
  }'
```

Este evento será:
1. Salvo no banco de dados (TelemetryDb)
2. Publicado no RabbitMQ
3. Consumido pelo Analysis.Worker
4. Processado e salvo como AnalysisResult

## Monitoramento

- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **Prometheus**: http://localhost:9090
- **Grafana**: http://localhost:3000 (admin/admin)

## Swagger UI

- **Identity.API**: http://localhost:5001/swagger
- **Property.API**: http://localhost:5002/swagger
- **Telemetry.API**: http://localhost:5003/swagger
