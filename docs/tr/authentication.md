# Kimlik doğrulama ve yetkilendirme

[← README](../../README.tr.md) | [English](../authentication.md)

## Bir istek nasıl kontrol edilir

Her istek `Authorization: Bearer <token>` taşır. Gateway ve her servis token'ın **imzasını, audience'ını, issuer'ını ve
süresini** doğrular (süre toleransı 30 saniye).

| Adım | Soru | Başarısızsa |
|---|---|---|
| Authentication | Token geçerli mi ve bu uygulama için mi? | `401` (sebebi `WWW-Authenticate` header'ında) |
| Authorization | Bu çağıran bunu yapabilir mi? | `403` |

- Gateway yalnızca giriş yapılmış olmasını ister ve token'ı aynen iletir.
- Rol ve sahiplik kontrolünü verinin sahibi olan servis yapar.
- Servisler başka header ya da gövdeyle gelen kullanıcı bilgisine güvenmez; token'dan okur.

## Policy'ler ve claim'ler

| Policy | Kural |
|---|---|
| `user` | token bir kişiye ait (client credentials token'ı kabul edilmez) |
| `admin` | token'da `admin` realm rolü var |
| `order-service` | token `order.api` client'ına ait (Payment) |

| `ICurrentUser` | Claim |
|---|---|
| `UserId` | `sub` |
| `UserName` | `preferred_username` |
| `Roles` | `realm_access.roles` |

## Servisler arası çağrılar

Basket → Catalog ve Discount, Order → Basket çağrıları gelen token'ı iletir (`ForwardTokenHandler`).

Order → Payment çağrısı Order servisinin kendi token'ıyla yapılır (client credentials, `ServiceTokenHandler`), çünkü
arka plan işinde kullanıcı yoktur. Token süresi dolmadan kısa süre öncesine kadar saklanır.

RabbitMQ mesajları kullanıcı token'ı taşımaz; kullanıcı id'si mesajın bir alanıdır.

Development ortamında `http` → `https` yönlendirmesi kapalıdır; yönlendirme takip edilirken `Authorization` header'ı
düşer.

## Token akışları

`POST http://localhost:8180/realms/tenant/protocol/openid-connect/token`

| Akış | `grant_type` | Token kime ait |
|---|---|---|
| Resource owner password (test için) | `password` | kullanıcıya |
| Client credentials | `client_credentials` | servise |

Token 5 dakika geçerlidir. Gerçek bir web uygulaması authorization code akışını kullanır.

## Keycloak realm'i

Keycloak ilk açılışta `keycloak/import/tenant-realm.json` dosyasını yükler. Client secret'ları dosyada yazmaz, `.env`'den
gelir.

| Ne | İçerik |
|---|---|
| Realm | `tenant` |
| Rol | `admin` |
| Kullanıcılar (yalnızca geliştirme) | `mert`, `adminuser` (`admin`) |
| `web` | standard flow, direct access grants, service account; yedi API için audience mapper |
| `order.api`, `catalog.api` | yalnızca service account (`payment.api` ve `file.api` audience'ı) |
| `basket.api`, `file.api`, `discount.api`, `payment.api`, `gateway.api` | yalnızca client id |
| `admin-cli` | `view-users`, `manage-users` yetkili service account |

### Realm'i değiştirmek

Var olan realm tekrar yüklenmez. Admin panelinde yaptığın değişikliği dosyaya da yaz. Dosyayı sıfırdan yükletmek için
Keycloak veritabanını sil (panelden eklenen kullanıcı ve ayarlar kaybolur):

```bash
docker compose rm -sf keycloak postgres.db.keycloak
docker volume ls | grep keycloak      # volume adı klasör adıyla başlar
docker volume rm <volume-adi>
docker compose up -d keycloak
```

## Servis ayarları

| `JwtOptions` | Anlamı |
|---|---|
| `Issuer` | her token'da olması gereken `iss` |
| `Audience` | uygulamanın adı, `aud` içinde aranır |
| `MetadataAddress` | Keycloak'a başka bir adresten ulaşılıyorsa imza anahtarlarının adresi (Docker) |
| `RequireHttpsMetadata` | yalnızca yerel geliştirmede `false` |

## Production'a çıkmadan

Keycloak'ı production modunda HTTPS ile çalıştır, demo kullanıcıları yükleme, password akışını kaldır, secret'ları bir
secret yöneticisinden al ve realm değişikliklerini `keycloak-config-cli` ya da Terraform gibi bir araçla uygula.
