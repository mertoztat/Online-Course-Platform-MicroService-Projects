# Local development

[← README](../README.md) | [Türkçe](tr/development.md)

Run the infrastructure in Docker and the applications from Rider or the terminal, so you can debug them.

## 1. Infrastructure

Create `.env` as in the [quick start](../README.md#quick-start), then:

```bash
docker compose up -d keycloak mongo.db.catalog mongo.db.discount redis.db.basket postgres.db.order rabbitmq
# web UIs (optional)
docker compose up -d mongo.db.catalog.ui mongo.db.discount.ui redis.db.basket.ui postgres.db.order.ui
```

| Service | Address |
|---|---|
| Keycloak | http://localhost:8180 |
| MongoDB (Catalog) / UI | `localhost:27030` / http://localhost:27032 |
| MongoDB (Discount) / UI | `localhost:27034` / http://localhost:27035 |
| Redis / UI | `localhost:6379` / http://localhost:27033 |
| PostgreSQL (Order) | `localhost:27036` |
| PostgreSQL (Keycloak) | `localhost:27038` |
| RabbitMQ / management UI | `localhost:5672` / http://localhost:15672 |
| Adminer (PostgreSQL UI) | http://localhost:27037 |

## 2. User secrets

Connection strings contain passwords and are not stored in the repository. Replace `<...>` with the values in `.env`:

```bash
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://<MONGO_USERNAME>:<MONGO_PASSWORD>@localhost:27030/?authSource=admin" --project Catalog.API
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://<MONGO_USERNAME>:<MONGO_PASSWORD>@localhost:27034/?authSource=admin" --project Discount.API
dotnet user-secrets set "RedisOptions:ConnectionString" "localhost:6379,password=<REDIS_PASSWORD>" --project Basket.API
dotnet user-secrets set "PostgresOptions:ConnectionString" "Host=localhost;Port=27036;Database=order-db;Username=<POSTGRES_USERNAME>;Password=<POSTGRES_PASSWORD>" --project Order.API
dotnet user-secrets set "BusOptions:UserName" "<RABBITMQ_USERNAME>" --project Catalog.API
dotnet user-secrets set "BusOptions:Password" "<RABBITMQ_PASSWORD>" --project Catalog.API
dotnet user-secrets set "BusOptions:UserName" "<RABBITMQ_USERNAME>" --project Order.API
dotnet user-secrets set "BusOptions:Password" "<RABBITMQ_PASSWORD>" --project Order.API
dotnet user-secrets set "BusOptions:UserName" "<RABBITMQ_USERNAME>" --project Basket.API
dotnet user-secrets set "BusOptions:Password" "<RABBITMQ_PASSWORD>" --project Basket.API
dotnet user-secrets set "BusOptions:UserName" "<RABBITMQ_USERNAME>" --project File.API
dotnet user-secrets set "BusOptions:Password" "<RABBITMQ_PASSWORD>" --project File.API
dotnet user-secrets set "BusOptions:UserName" "<RABBITMQ_USERNAME>" --project Discount.API
dotnet user-secrets set "BusOptions:Password" "<RABBITMQ_PASSWORD>" --project Discount.API
dotnet user-secrets set "ServiceTokenOptions:ClientSecret" "<ORDER_API_CLIENT_SECRET>" --project Order.API
```

A missing setting stops the application at start-up.

## 3. Order database

```bash
dotnet tool restore
dotnet ef database update --project Order.Infrastructure --startup-project Order.API
```

## 4. Run

```bash
dotnet run --project Gateway.API  --launch-profile http   # http://localhost:5140
dotnet run --project Catalog.API  --launch-profile http   # http://localhost:5029/swagger
dotnet run --project Basket.API   --launch-profile http   # http://localhost:5288/swagger
dotnet run --project Discount.API --launch-profile http   # http://localhost:5100/swagger
dotnet run --project File.API     --launch-profile http   # http://localhost:5110/swagger
dotnet run --project Order.API    --launch-profile http   # http://localhost:5120/swagger
dotnet run --project Payment.API  --launch-profile http   # http://localhost:5130/swagger
```

## 5. Request files

`Keycloak.http` gets the tokens and every service except Payment has its own `.http` file (JetBrains HTTP client, environment `dev`).
The secrets are read from `http-client.private.env.json` in the repository root, which is git-ignored. Its values are the
same as in `.env`:

```json
{
  "dev": {
    "webSecret": "<WEB_CLIENT_SECRET>",
    "orderApiSecret": "<ORDER_API_CLIENT_SECRET>",
    "catalogApiSecret": "<CATALOG_API_CLIENT_SECRET>",
    "adminCliSecret": "<ADMIN_CLI_CLIENT_SECRET>"
  }
}
```

Run the `mert` and `adminuser` requests first; the other files use the tokens they store. Payment accepts only the token
of the `order.api` client.

## Conventions

- One folder per feature: request, handler, validator and endpoint together.
- Handlers return `ServiceResult` / `ServiceResult<T>`; endpoints turn it into an HTTP response with `.ToResult()`.
- `ValidationBehavior` runs the validators before the handler and returns `400` on errors.
- Messages are in `MicroService.Bus`, consumers in the `Consumers/` folder of a service. A consumer class that shares a
  message with another service needs its own name, because the name becomes the queue name.
- Basket logic lives in the `BasketData` model, order rules in `Order.Domain`.
- Commit messages use `feat:`, `fix:`, `chore:`, `docs:`, `refactor:` and are written in English.
