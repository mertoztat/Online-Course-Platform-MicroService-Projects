# MicroService Project

[Türkçe](README.md) | **English**

A .NET 8 microservices project for selling online courses. Each service owns its data, authentication is done with
Keycloak, and outside requests go through an API gateway. The code is organised by feature (**vertical slice**).

```
Client ──> Gateway (YARP) ──> Catalog / Basket / Discount / File / Order
                                 Basket ──> Catalog (price), Discount (discount rate)
                                 Order  ──> Basket (basket), Payment (payment)
Keycloak issues the tokens; the gateway and every service validate the token themselves
```

## Services

| Project | Responsibility | Data | Local port | Docker port |
|---|---|---|---|---|
| `Gateway.API` | Single entry point (YARP), token check | - | 5140 | 5007 |
| `Catalog.API` | Categories and courses | MongoDB | 5029 | 5001 |
| `Basket.API` | The user's basket and coupon | Redis | 5288 | 5002 |
| `Discount.API` | Creating and reading coupons | MongoDB | 5100 | 5003 |
| `File.API` | Image upload and delete | Disk / volume | 5110 | 5004 |
| `Order.API` | Creating orders | PostgreSQL | 5120 | 5005 |
| `Payment.API` | Payment (mock provider for now) | In memory | 5130 | 5006 |

- `Order.Domain`, `Order.Application`, `Order.Infrastructure`: the layers of the Order service.
- `MicroService.Shared`: common code (`ServiceResult`, validation, versioning, Swagger, JWT validation, current user,
  token forwarding).
- `Order.Domain.Tests`, `Order.Application.Tests`: unit tests.

## Requirements

- .NET SDK 8 (`global.json`)
- Docker (for the databases and Keycloak)

## Setup

### 1. `.env` file

Copy `.env.example` to `.env` and fill in the passwords (`.env` is not committed):

```
MONGO_USERNAME=admin
MONGO_PASSWORD=...
REDIS_PASSWORD=...
REDIS_UI_USERNAME=admin
REDIS_UI_PASSWORD=...
POSTGRES_USERNAME=admin
POSTGRES_PASSWORD=...
KEYCLOAK_ADMIN_USERNAME=admin
KEYCLOAK_ADMIN_PASSWORD=...
# Keycloak client secrets: any long random text (e.g. openssl rand -hex 24)
WEB_CLIENT_SECRET=...
ORDER_API_CLIENT_SECRET=...
CATALOG_API_CLIENT_SECRET=...
ADMIN_CLI_CLIENT_SECRET=...
```

### 2. Start the infrastructure

```bash
docker compose up -d keycloak mongo.db.catalog mongo.db.discount redis.db.basket postgres.db.order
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
| Adminer (PostgreSQL UI) | http://localhost:27037 |

### 3. User secrets

Connection strings contain passwords and are not stored in the repository. Replace `<...>` with the values in `.env`:

```bash
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://<MONGO_USERNAME>:<MONGO_PASSWORD>@localhost:27030/?authSource=admin" --project Catalog.API
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://<MONGO_USERNAME>:<MONGO_PASSWORD>@localhost:27034/?authSource=admin" --project Discount.API
dotnet user-secrets set "RedisOptions:ConnectionString" "localhost:6379,password=<REDIS_PASSWORD>" --project Basket.API
dotnet user-secrets set "PostgresOptions:ConnectionString" "Host=localhost;Port=27036;Database=order-db;Username=<POSTGRES_USERNAME>;Password=<POSTGRES_PASSWORD>" --project Order.API
```

A missing setting stops the application at start-up (`ValidateOnStart`).

### 4. Order database

```bash
dotnet tool restore
dotnet ef database update --project Order.Infrastructure --startup-project Order.API
```

### 5. Keycloak

No manual setup: on its first start Keycloak loads `keycloak/import/tenant-realm.json` (`--import-realm`). The client
secrets are not written in the file, they are read from `.env`.

| What | Content |
|---|---|
| Realm | `tenant` |
| Role | `admin` |
| Test users (development only) | `mert` / `password`, `adminuser` / `password` (`admin`) |
| `web` | standard flow, direct access grants, service account; audience mappers for the seven APIs |
| `order.api`, `catalog.api` | service account only (audience `payment.api` and `file.api`) |
| `basket.api`, `file.api`, `discount.api`, `payment.api`, `gateway.api` | client id only |
| `admin-cli` | service account; `view-users`, `manage-users` |

Admin console: http://localhost:8180/admin (admin credentials from `.env`).

**When you change a setting:** the file is skipped if the realm already exists. Write what you change in the console into
`tenant-realm.json` too, or new installations start with the old settings. Loading the file from scratch means deleting
the Keycloak database (users and settings added in the console are deleted with it):

```bash
docker compose rm -sf keycloak postgres.db.keycloak
docker volume rm microservice_project_postgres.db.keycloak.volume
docker compose up -d keycloak
```

This approach is for development. In production do not load test users, manage the settings with a tool that applies
changes to an existing realm (e.g. `keycloak-config-cli` or Terraform) and take the secrets from a secret manager.

**Secrets for the `.http` files:** create `http-client.private.env.json` in the repository root (git-ignored), with the
same values as in `.env`:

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

## Running

From Rider or from a terminal, each in its own terminal:

```bash
dotnet run --project Gateway.API  --launch-profile http
dotnet run --project Catalog.API  --launch-profile http
dotnet run --project Basket.API   --launch-profile http
dotnet run --project Discount.API --launch-profile http
dotnet run --project File.API     --launch-profile http
dotnet run --project Order.API    --launch-profile http
dotnet run --project Payment.API  --launch-profile http
```

Swagger (Development only): `http://localhost:<port>/swagger`. The gateway has no Swagger.

To run everything in Docker: `docker compose up -d --build`

## Authentication and authorization

Every request needs `Authorization: Bearer <token>`. The gateway and each service check the token's **signature,
audience (`aud`), issuer and lifetime** (30 seconds of clock tolerance).

- **Authentication:** a missing or invalid token gets `401`. The `WWW-Authenticate` header says why.
- **Authorization:** a valid token without enough permission gets `403`.
- The gateway only checks that the caller is signed in and forwards the token unchanged. Roles and ownership are checked
  by the service.
- `user` policy: the token must belong to a user (client credentials tokens are refused).
- `admin` policy: the token must have the `admin` realm role.
- The user is read from the token (`ICurrentUser`): `sub` → user id, `preferred_username` → user name,
  `realm_access.roles` → roles.
- Services forward the incoming token when they call each other (`ForwardTokenHandler`).
- The `http` → `https` redirect is off in Development: a redirect drops the `Authorization` header.

**Getting a token** (`Keycloak.http`, `dev` environment in Rider):
`POST http://localhost:8180/realms/tenant/protocol/openid-connect/token`

| Flow | `grant_type` | Token belongs to |
|---|---|---|
| Resource owner password (testing only) | `password` | a user |
| Client credentials | `client_credentials` | a service |

A token lives for 5 minutes.

**Service settings** (`JwtOptions`): `Issuer`, `Audience`, `MetadataAddress` (`keycloak:8080` inside Docker),
`RequireHttpsMetadata` (`false` locally only).

## API

Routes are versioned (`api/v1/...`). Below, **signed in** = any valid token, **user** = the `user` policy.

**Catalog**

| Action | Route | Access |
|---|---|---|
| List / get categories | `GET api/v1/categories`, `GET api/v1/categories/{id}` | signed in |
| Create / update / delete a category | `POST`, `PUT api/v1/categories`, `DELETE api/v1/categories/{id}` | `admin` |
| List / get courses | `GET api/v1/courses`, `GET api/v1/courses/{id}` | signed in |
| Courses of a user | `GET api/v1/courses/user/{userId}` | that user or `admin` |
| Create a course | `POST api/v1/courses` (the owner is the user of the token) | user |
| Update / delete a course | `PUT api/v1/courses`, `DELETE api/v1/courses/{id}` | owner or `admin` |

**Basket** (one basket per user)

| Action | Route | Access |
|---|---|---|
| Get / delete the basket | `GET`, `DELETE api/v1/basket` | user |
| Add a course: `{ "courseId" }` | `POST api/v1/basket/items` | user |
| Remove a course | `DELETE api/v1/basket/items/{courseId}` | user |
| Apply a coupon: `{ "coupon" }` / remove it | `POST`, `DELETE api/v1/basket/coupon` | user |

The course name, price and image come from Catalog and the discount rate from Discount; the client cannot set them.

**Discount**

| Action | Route | Access |
|---|---|---|
| Create a coupon (`code` up to 10 characters, `rate` above 0 and below 100) | `POST api/v1/discounts` | `admin` |
| Get by code (unknown → `404`, expired → `400`) | `GET api/v1/discounts/{code}` | signed in |

**File**

| Action | Route | Access |
|---|---|---|
| Upload an image (`multipart/form-data`, field `file`; jpg, jpeg, png, webp; up to 5 MB) | `POST api/v1/files` | user |
| Delete an image | `DELETE api/v1/files/{fileName}` | `admin` |
| Show an image | `GET /files/{fileName}` | public |

The server generates the file name. Files are written to `wwwroot/files` (`file.api.volume` in Docker).

**Order**

| Action | Route | Access |
|---|---|---|
| Create an order: `{ "address": { "line", "district", "city", "zipCode" } }` | `POST api/v1/orders` | user |

Items are read from the basket → the order is saved as `WaitingForPayment` → Payment is asked to charge → it becomes
`Paid`. An order with nothing to pay is refused.

**Payment** (not exposed through the gateway)

| Action | Route | Access |
|---|---|---|
| Charge: `{ "orderId", "orderCode", "buyerId", "amount" }` | `POST api/v1/payments` | signed in |

The mock provider runs in Development only. Repeating a request returns the same payment (`201`, then `200`); the same
order with another amount gets `409`.

## Testing

```bash
dotnet test
```

**By hand:** first run the `mert` and `adminuser` requests in `Keycloak.http`. In Swagger press *Authorize* and paste the
token without the word `Bearer`; each service also has a sample `.http` file. A sample flow:

1. `adminuser`: create a category.
2. `mert`: create a course.
3. `adminuser`: create a coupon.
4. `mert`: add the course to the basket, apply the coupon, place the order.

## Code structure and conventions

```
Catalog.API/Features/<Resource>/<Feature>/   e.g. Courses/Create/
    CreateCourseCommand.cs           request
    CreateCourseCommandHandler.cs    business logic
    CreateCourseCommandValidator.cs  FluentValidation rules
    CreateCourseEndpoint.cs          HTTP route and its access rule
```

- Handlers return `ServiceResult` / `ServiceResult<T>`, endpoints turn it into an HTTP response with `.ToResult()`.
- `ValidationBehavior` runs the validators before the handler and returns `400` on errors.
- Basket logic lives in the `BasketData` model, order rules in `Order.Domain`.
- Commit messages: `feat:`, `fix:`, `chore:`, `refactor:` prefixes, in English.

## Known gaps and next steps

- Payment also accepts a user's token; it will be limited to `order.api`.
- The basket is not cleared after an order (planned with RabbitMQ / MassTransit).
- There is no job that cancels unpaid orders and no endpoint to list or get orders.
- Coupons have no usage limit, deactivation or listing; `GET discounts/{code}` has no rate limit.
- A very high rate on a very cheap course can round the amount to 0; the order is then refused.
- File.API builds the image URL from the request it receives; this needs to be adjusted behind the gateway.
- There is no sign-up or sign-in screen (Razor web app) yet.
