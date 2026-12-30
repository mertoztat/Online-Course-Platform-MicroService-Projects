# Online Course Platform — .NET 8 Microservices

**English** | [Türkçe](README.tr.md)

[![CI](https://github.com/mertoztat/Online-Course-Platform-MicroService-Projects/actions/workflows/ci.yml/badge.svg)](https://github.com/mertoztat/Online-Course-Platform-MicroService-Projects/actions/workflows/ci.yml)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Keycloak](https://img.shields.io/badge/Keycloak-OAuth%202.0%20%2F%20OIDC-4D4D4D?logo=keycloak&logoColor=white)
![YARP](https://img.shields.io/badge/API%20Gateway-YARP-0078D4)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-8-47A248?logo=mongodb&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-7-DC382D?logo=redis&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-4-FF6600?logo=rabbitmq&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)

The backend of an online course store, built as independent services behind an API gateway. A user browses courses, adds
them to a basket, applies a coupon and places an order; every step is authenticated and authorized with Keycloak.

## Highlights

- **Seven deployable applications**: a gateway and six services, each service owning its data.
- **Security in depth**: the gateway and every service validate the JWT themselves (signature, audience, issuer,
  lifetime). Access is decided by role and by resource ownership.
- **Server-authoritative pricing**: the client sends only a course id and a coupon code; price and discount rate are read
  from the services that own them.
- **A domain model for orders**: Clean Architecture with an order aggregate that enforces its own rules, optimistic
  concurrency on PostgreSQL and idempotent payment requests.
- **Asynchronous messaging** (RabbitMQ and MassTransit): course pictures, basket clean-up and coupons are handled by
  consumers, outside the request.
- **Service identity**: Payment accepts only the Order service, which signs in with client credentials.
- **Vertical slices and CQRS** (MediatR) in the services: one folder per feature.
- **Reproducible environment**: Docker Compose, with the Keycloak realm kept as code.

## Architecture

```mermaid
flowchart LR
    client["Client"] --> gateway["API Gateway<br/>(YARP)"]
    client -. "gets a token" .-> keycloak["Keycloak"]

    gateway --> catalog["Catalog"]
    gateway --> basket["Basket"]
    gateway --> discount["Discount"]
    gateway --> files["File"]
    gateway --> order["Order"]

    catalog & files & order & basket & discount -. "messages" .- bus["RabbitMQ"]

    basket -- "price" --> catalog
    basket -- "discount rate" --> discount
    order -- "basket" --> basket
    order -- "charge" --> payment["Payment"]

    catalog --- mongoCatalog[("MongoDB")]
    discount --- mongoDiscount[("MongoDB")]
    basket --- redis[("Redis")]
    order --- postgres[("PostgreSQL")]
    files --- disk[("Volume")]
```

### Placing an order

```mermaid
sequenceDiagram
    actor User
    participant Keycloak
    participant Gateway
    participant Order
    participant Basket
    participant Payment
    participant RabbitMQ
    participant Discount

    User->>Keycloak: sign in
    Keycloak-->>User: access token (JWT)
    User->>Gateway: POST /api/v1/orders with the token
    Gateway->>Order: forward the validated request
    Order->>Basket: read the basket (same token)
    Basket-->>Order: items and discount rate
    Order->>Order: apply domain rules, save as WaitingForPayment
    Order->>Payment: request the payment (token of the Order service)
    Payment-->>Order: payment id
    Order->>Order: mark as Paid
    Order->>RabbitMQ: OrderCreatedEvent
    Order-->>User: 201 Created
    RabbitMQ-->>Basket: delete the basket
    RabbitMQ-->>Discount: mark the used coupon, create a new one
```

If the payment can't be confirmed, the order stays `WaitingForPayment`. A background job in Order asks Payment about
those orders, marks the charged ones as `Paid` and publishes the same event. It pauses when there is nothing to wait for
and wakes up with the next order.

### Messages

| Message | Published by | Consumed by | Effect |
|---|---|---|---|
| `UploadCoursePictureCommand` | Catalog | File | saves the picture of a new course |
| `CoursePictureUploadedEvent` | File | Catalog | sets the image URL of the course |
| `OrderCreatedEvent` | Order | Basket | deletes the basket of the buyer |
| `OrderCreatedEvent` | Order | Discount | marks the coupon as used and gives a new 10% coupon for one month |

Known limits: publishing has no timeout or outbox, so a request that publishes waits while RabbitMQ is down; the mock
Payment service forgets its payments when it restarts.

## Services

| Service | Responsibility | Storage | Port (Docker) |
|---|---|---|---|
| Gateway | Single entry point, authentication | - | 5007 |
| Catalog | Categories and courses | MongoDB | 5001 |
| Basket | Basket and coupon of each user | Redis | 5002 |
| Discount | Coupon codes | MongoDB | 5003 |
| File | Image upload and serving | Volume | 5004 |
| Order | Order creation, order history and order rules | PostgreSQL | 5005 |
| Payment | Payments (mock provider) | In memory | 5006 |

## Tech stack

| Area | Used |
|---|---|
| Runtime and API | .NET 8, ASP.NET Core Minimal APIs, API versioning, Swagger |
| Patterns | Vertical slice, CQRS with MediatR, Clean Architecture and DDD (Order), Repository and Unit of Work |
| Data | EF Core 8 (PostgreSQL and MongoDB providers), Redis |
| Communication | HTTP with Refit, RabbitMQ 4 with MassTransit 8, YARP reverse proxy |
| Security | Keycloak 26, OAuth 2.0 / OpenID Connect, JWT bearer, policy-based authorization |
| Quality | FluentValidation, AutoMapper, xUnit |
| Operations | Docker, Docker Compose |

## Quick start

You need Docker and the .NET 8 SDK.

```bash
git clone https://github.com/mertoztat/Online-Course-Platform-MicroService-Projects.git microservice-project
cd microservice-project

# 1. create .env with random passwords and client secrets
awk -F= '/^[A-Z_]+=$/ { cmd = "openssl rand -hex 16"; cmd | getline value; close(cmd); print $1 "=" value; next } { print }' .env.example > .env

# 2. build and start everything (the Keycloak realm is imported on the first start)
docker compose up -d --build

# 3. create the order database
source .env
dotnet tool restore
PostgresOptions__ConnectionString="Host=localhost;Port=27036;Database=order-db;Username=$POSTGRES_USERNAME;Password=$POSTGRES_PASSWORD" \
  dotnet ef database update --project Order.Infrastructure --startup-project Order.API
```

Until step 3 is done, Order logs an error that the `orders` table does not exist; it recovers by itself.

### Try it

Keycloak needs a few seconds on its first start. Then get a token and call the gateway (`jq` required):

```bash
source .env
TOKEN=$(curl -s http://localhost:8180/realms/tenant/protocol/openid-connect/token \
  -d grant_type=password -d client_id=web -d client_secret="$WEB_CLIENT_SECRET" \
  -d username=adminuser -d password=password | jq -r .access_token)

curl -i -X POST http://localhost:5007/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"name":"Software"}'
```

The same request without a token returns `401`, and with the token of `mert` it returns `403`.

Each service has Swagger at `http://localhost:<port>/swagger`: press **Authorize** and paste the token.

| Demo user | Password | Role |
|---|---|---|
| `mert` | `password` | - |
| `adminuser` | `password` | `admin` |

The demo users and `start-dev` mode of Keycloak are for local development only.

## Security model

| Operation | Who may do it |
|---|---|
| Any request through the gateway (except image downloads) | a caller with a valid token |
| Basket and order | a signed-in user, on their own data |
| Create, update, delete categories; create coupons; delete images | `admin` |
| Use a coupon | its owner, or anyone for a campaign code; once per user |
| Take or look up a payment | the Order service only |
| Update or delete a course | its owner or an `admin` |

Details: [authentication and authorization](docs/authentication.md).

## Project structure

```
Gateway.API/              reverse proxy
Catalog.API/              Features/<Resource>/<Feature>/  (command, handler, validator, endpoint)
Basket.API/  Discount.API/  File.API/  Payment.API/
Order.API/                endpoints
Order.Application/        use cases and contracts
Order.Domain/             aggregate and business rules
Order.Infrastructure/     persistence and clients of other services
MicroService.Bus/         messages and the RabbitMQ setup
MicroService.Shared/      result type, validation, versioning, Swagger, authentication
keycloak/import/          realm as code
```

## Tests

```bash
dotnet test
```

165 unit tests cover the order domain and the order use cases.

## Roadmap

- [x] Services with their own databases and an API gateway
- [x] Authentication and role / ownership based authorization with Keycloak
- [x] Server-side price and discount calculation
- [x] Order history: paged list and detail of the user's own orders
- [x] Keycloak realm as code and a Dockerized environment
- [x] Messaging with RabbitMQ / MassTransit
- [x] Payment requests accepted only from the Order service (client credentials)
- [x] Job that completes orders whose payment arrived late
- [x] One use per user for a coupon, campaign coupons
- [ ] Job that cancels unpaid orders
- [ ] Publish timeout and outbox
- [ ] Coupon management, rate limiting
- [ ] Gateway image URLs also for direct uploads
- [x] CI: build, tests and Docker images on every push
- [ ] Web application, tests for the other services, observability

## Documentation

- [Local development](docs/development.md)
- [Authentication and authorization](docs/authentication.md)
- [API reference](docs/api.md)
