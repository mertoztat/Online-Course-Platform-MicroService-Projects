# Authentication and authorization

[← README](../README.md) | [Türkçe](tr/authentication.md)

## How a request is checked

Every request carries `Authorization: Bearer <token>`. The gateway and each service verify the **signature, audience,
issuer and lifetime** of the token (30 seconds of clock tolerance).

| Step | Question | Failure |
|---|---|---|
| Authentication | Is the token valid and meant for this application? | `401` (the `WWW-Authenticate` header says why) |
| Authorization | May this caller do this? | `403` |

- The gateway only requires a signed-in caller and forwards the token unchanged.
- Roles and ownership are checked by the service that owns the data.
- Services never trust user information sent in other headers or in the body; they read it from the token.

## Policies and claims

| Policy | Rule |
|---|---|
| `user` | the token belongs to a person (client credentials tokens are refused) |
| `admin` | the token has the `admin` realm role |
| `order-service` | the token belongs to the `order.api` client (Payment) |

| `ICurrentUser` | Claim |
|---|---|
| `UserId` | `sub` |
| `UserName` | `preferred_username` |
| `Roles` | `realm_access.roles` |

## Calls between services

Basket → Catalog and Discount, and Order → Basket, send the incoming token on (`ForwardTokenHandler`).

Order → Payment uses the token of the Order service itself (client credentials, `ServiceTokenHandler`), because the
background job has no user. The token is kept until shortly before it expires.

Messages on RabbitMQ carry no user token; the user id is a field of the message.

In Development the `http` → `https` redirect is off, because following a redirect drops the `Authorization` header.

## Token flows

`POST http://localhost:8180/realms/tenant/protocol/openid-connect/token`

| Flow | `grant_type` | Token belongs to |
|---|---|---|
| Resource owner password (for testing) | `password` | a user |
| Client credentials | `client_credentials` | a service |

A token lives for 5 minutes. A real web application would use the authorization code flow.

## Keycloak realm

Keycloak loads `keycloak/import/tenant-realm.json` on its first start. Client secrets are not written in the file; they
come from `.env`.

| What | Content |
|---|---|
| Realm | `tenant` |
| Role | `admin` |
| Users (development only) | `mert`, `adminuser` (`admin`) |
| `web` | standard flow, direct access grants, service account; audience mappers for the seven APIs |
| `order.api`, `catalog.api` | service account only (audience `payment.api` and `file.api`) |
| `basket.api`, `file.api`, `discount.api`, `payment.api`, `gateway.api` | client id only |
| `admin-cli` | service account with `view-users`, `manage-users` |

### Changing the realm

An existing realm is not imported again. Write what you change in the admin console into the file too. To load the file
from scratch, delete the Keycloak database (users and settings added in the console are lost):

```bash
docker compose rm -sf keycloak postgres.db.keycloak
docker volume ls | grep keycloak      # the volume name starts with the folder name
docker volume rm <volume-name>
docker compose up -d keycloak
```

## Service settings

| `JwtOptions` | Meaning |
|---|---|
| `Issuer` | the `iss` every token must have |
| `Audience` | the name of the application, expected in `aud` |
| `MetadataAddress` | where to find the signing keys when Keycloak is reached by another address (Docker) |
| `RequireHttpsMetadata` | `false` for local development only |

## Before production

Run Keycloak in production mode over HTTPS, do not load the demo users, remove the password flow, take secrets from a
secret manager and apply realm changes with a tool such as `keycloak-config-cli` or Terraform.
