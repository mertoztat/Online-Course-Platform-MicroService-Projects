# MicroService Project

**Türkçe** | [English](README.en.md)

Online kurs satışı yapan bir .NET 8 mikroservis projesi. Her servis kendi verisini tutar, kimlik doğrulama Keycloak ile
yapılır, dışarıdan gelen istekler API Gateway'den geçer. Kod **vertical slice** mantığıyla özelliğe göre klasörlenir.

```
İstemci ──> Gateway (YARP) ──> Catalog / Basket / Discount / File / Order
                                  Basket ──> Catalog (fiyat), Discount (indirim oranı)
                                  Order  ──> Basket (sepet),  Payment (ödeme)
Keycloak: token'ları verir; Gateway ve her servis token'ı kendisi doğrular
```

## Servisler

| Proje | Görevi | Veri | Yerel port | Docker port |
|---|---|---|---|---|
| `Gateway.API` | Tek giriş noktası (YARP), token kontrolü | - | 5140 | 5007 |
| `Catalog.API` | Kategori ve kurs yönetimi | MongoDB | 5029 | 5001 |
| `Basket.API` | Kullanıcının sepeti ve kuponu | Redis | 5288 | 5002 |
| `Discount.API` | Kupon oluşturma ve sorgulama | MongoDB | 5100 | 5003 |
| `File.API` | Görsel yükleme ve silme | Disk / volume | 5110 | 5004 |
| `Order.API` | Sipariş oluşturma | PostgreSQL | 5120 | 5005 |
| `Payment.API` | Ödeme (şimdilik sahte sağlayıcı) | Bellek | 5130 | 5006 |

- `Order.Domain`, `Order.Application`, `Order.Infrastructure`: Order servisinin katmanları.
- `MicroService.Shared`: ortak kod (`ServiceResult`, doğrulama, versiyonlama, Swagger, JWT doğrulama, mevcut kullanıcı,
  token iletme).
- `Order.Domain.Tests`, `Order.Application.Tests`: birim testleri.

## Gereksinimler

- .NET SDK 8 (`global.json`)
- Docker (veritabanları ve Keycloak için)

## Kurulum

### 1. `.env` dosyası

`.env.example` dosyasını `.env` olarak kopyala ve şifreleri doldur (`.env` git'e girmez):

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
# Keycloak client secret'ları: uzun rastgele bir metin (ör. openssl rand -hex 24)
WEB_CLIENT_SECRET=...
ORDER_API_CLIENT_SECRET=...
CATALOG_API_CLIENT_SECRET=...
ADMIN_CLI_CLIENT_SECRET=...
```

### 2. Altyapıyı başlat

```bash
docker compose up -d keycloak mongo.db.catalog mongo.db.discount redis.db.basket postgres.db.order
# arayüzler (isteğe bağlı)
docker compose up -d mongo.db.catalog.ui mongo.db.discount.ui redis.db.basket.ui postgres.db.order.ui
```

| Servis | Adres |
|---|---|
| Keycloak | http://localhost:8180 |
| MongoDB (Catalog) / arayüzü | `localhost:27030` / http://localhost:27032 |
| MongoDB (Discount) / arayüzü | `localhost:27034` / http://localhost:27035 |
| Redis / arayüzü | `localhost:6379` / http://localhost:27033 |
| PostgreSQL (Order) | `localhost:27036` |
| PostgreSQL (Keycloak) | `localhost:27038` |
| Adminer (PostgreSQL arayüzü) | http://localhost:27037 |

### 3. User-secrets

Şifre içeren bağlantı dizeleri repoda tutulmaz. `<...>` yerlerine `.env`'deki değerleri yaz:

```bash
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://<MONGO_USERNAME>:<MONGO_PASSWORD>@localhost:27030/?authSource=admin" --project Catalog.API
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://<MONGO_USERNAME>:<MONGO_PASSWORD>@localhost:27034/?authSource=admin" --project Discount.API
dotnet user-secrets set "RedisOptions:ConnectionString" "localhost:6379,password=<REDIS_PASSWORD>" --project Basket.API
dotnet user-secrets set "PostgresOptions:ConnectionString" "Host=localhost;Port=27036;Database=order-db;Username=<POSTGRES_USERNAME>;Password=<POSTGRES_PASSWORD>" --project Order.API
```

Eksik ayar varsa uygulama açılışta hata verir (`ValidateOnStart`).

### 4. Order veritabanı

```bash
dotnet tool restore
dotnet ef database update --project Order.Infrastructure --startup-project Order.API
```

### 5. Keycloak

Elle ayar gerekmez: Keycloak ilk açılışta `keycloak/import/tenant-realm.json` dosyasını yükler (`--import-realm`).
Client secret'ları dosyada yazmaz, `.env`'den okunur.

| Ne | İçerik |
|---|---|
| Realm | `tenant` |
| Rol | `admin` |
| Test kullanıcıları (yalnızca geliştirme) | `mert` / `password`, `adminuser` / `password` (`admin`) |
| `web` | standard flow, direct access grants, service account; yedi API için audience mapper |
| `order.api`, `catalog.api` | yalnızca service account (sırasıyla `payment.api` ve `file.api` audience'ı) |
| `basket.api`, `file.api`, `discount.api`, `payment.api`, `gateway.api` | yalnızca client id |
| `admin-cli` | service account; `view-users`, `manage-users` |

Panel: http://localhost:8180/admin (`.env`'deki admin bilgileri).

**Ayar değiştirirsen:** Realm zaten varsa dosya atlanır. Panelde yaptığın değişikliği `tenant-realm.json`'a da yaz,
yoksa yeni kurulumlar eski ayarla açılır. Dosyayı sıfırdan yükletmek için Keycloak veritabanını silmen gerekir
(panelden eklediğin kullanıcı ve ayarlar da silinir):

```bash
docker compose rm -sf keycloak postgres.db.keycloak
docker volume rm microservice_project_postgres.db.keycloak.volume
docker compose up -d keycloak
```

Bu yöntem geliştirme içindir. Production'da test kullanıcıları yüklenmemeli, ayarlar mevcut realm'e uygulayan bir araçla
(ör. `keycloak-config-cli` ya da Terraform) yönetilmeli, secret'lar bir secret yöneticisinden gelmelidir.

**`.http` dosyaları için secret'lar:** Repo köküne `http-client.private.env.json` oluştur (git'e girmez), değerler
`.env`'dekilerle aynıdır:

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

## Çalıştırma

Rider'dan ya da terminalden, her biri ayrı terminalde:

```bash
dotnet run --project Gateway.API  --launch-profile http
dotnet run --project Catalog.API  --launch-profile http
dotnet run --project Basket.API   --launch-profile http
dotnet run --project Discount.API --launch-profile http
dotnet run --project File.API     --launch-profile http
dotnet run --project Order.API    --launch-profile http
dotnet run --project Payment.API  --launch-profile http
```

Swagger (yalnızca Development): `http://localhost:<port>/swagger`. Gateway'in Swagger'ı yoktur.

Her şeyi Docker içinde çalıştırmak için: `docker compose up -d --build`

## Kimlik doğrulama ve yetkilendirme

Her istek `Authorization: Bearer <token>` ister. Gateway ve her servis token'ın **imzasını, audience'ını (`aud`),
issuer'ını ve süresini** kontrol eder (süre toleransı 30 saniye).

- **Authentication:** token yoksa ya da geçersizse `401`. Sebebi `WWW-Authenticate` header'ında yazar.
- **Authorization:** token geçerli ama yetki yetmiyorsa `403`.
- Gateway yalnızca "giriş yapılmış mı" diye bakar ve token'ı aynen iletir. Rol ve sahiplik kontrolünü servis yapar.
- `user` policy'si: token bir kullanıcıya ait olmalı (client credentials token'ı kabul edilmez).
- `admin` policy'si: token'da `admin` realm rolü olmalı.
- Kullanıcı bilgisi token'dan okunur (`ICurrentUser`): `sub` → kullanıcı id'si, `preferred_username` → kullanıcı adı,
  `realm_access.roles` → roller.
- Servisler birbirini çağırırken gelen token'ı iletir (`ForwardTokenHandler`).
- Development ortamında `http` → `https` yönlendirmesi kapalıdır: yönlendirme `Authorization` header'ını düşürür.

**Token alma** (`Keycloak.http`, Rider'da ortam `dev`):
`POST http://localhost:8180/realms/tenant/protocol/openid-connect/token`

| Akış | `grant_type` | Kime ait |
|---|---|---|
| Resource owner password (yalnızca test) | `password` | kullanıcıya |
| Client credentials | `client_credentials` | servise |

Token 5 dakika geçerlidir.

**Servis ayarları** (`JwtOptions`): `Issuer`, `Audience`, `MetadataAddress` (Docker içinde `keycloak:8080`),
`RequireHttpsMetadata` (yalnızca yerelde `false`).

## API

Adresler versiyonludur (`api/v1/...`). Aşağıda **giriş** = geçerli herhangi bir token, **kullanıcı** = `user` policy'si.

**Catalog**

| İşlem | Adres | Yetki |
|---|---|---|
| Kategori listele / getir | `GET api/v1/categories`, `GET api/v1/categories/{id}` | giriş |
| Kategori ekle / güncelle / sil | `POST`, `PUT api/v1/categories`, `DELETE api/v1/categories/{id}` | `admin` |
| Kurs listele / getir | `GET api/v1/courses`, `GET api/v1/courses/{id}` | giriş |
| Kullanıcının kursları | `GET api/v1/courses/user/{userId}` | kendisi ya da `admin` |
| Kurs ekle | `POST api/v1/courses` (sahibi token'daki kullanıcı) | kullanıcı |
| Kurs güncelle / sil | `PUT api/v1/courses`, `DELETE api/v1/courses/{id}` | sahibi ya da `admin` |

**Basket** (her kullanıcının kendi sepeti)

| İşlem | Adres | Yetki |
|---|---|---|
| Sepeti getir / sil | `GET`, `DELETE api/v1/basket` | kullanıcı |
| Kurs ekle: `{ "courseId" }` | `POST api/v1/basket/items` | kullanıcı |
| Kurs çıkar | `DELETE api/v1/basket/items/{courseId}` | kullanıcı |
| Kupon uygula: `{ "coupon" }` / kaldır | `POST`, `DELETE api/v1/basket/coupon` | kullanıcı |

Kursun adı, fiyatı ve görseli Catalog'dan, indirim oranı Discount'tan okunur; istemci bunları belirleyemez.

**Discount**

| İşlem | Adres | Yetki |
|---|---|---|
| Kupon oluştur (`code` en fazla 10 karakter, `rate` 0'dan büyük ve 100'den küçük) | `POST api/v1/discounts` | `admin` |
| Koda göre getir (yok → `404`, süresi dolmuş → `400`) | `GET api/v1/discounts/{code}` | giriş |

**File**

| İşlem | Adres | Yetki |
|---|---|---|
| Görsel yükle (`multipart/form-data`, alan adı `file`; jpg, jpeg, png, webp; en fazla 5 MB) | `POST api/v1/files` | kullanıcı |
| Görsel sil | `DELETE api/v1/files/{fileName}` | `admin` |
| Görseli göster | `GET /files/{fileName}` | herkese açık |

Dosya adını sunucu üretir. Dosyalar `wwwroot/files` klasörüne (Docker'da `file.api.volume`) yazılır.

**Order**

| İşlem | Adres | Yetki |
|---|---|---|
| Sipariş oluştur: `{ "address": { "line", "district", "city", "zipCode" } }` | `POST api/v1/orders` | kullanıcı |

Kalemler sepetten okunur → sipariş `WaitingForPayment` olarak kaydedilir → Payment'tan ödeme istenir → `Paid` olur.
Ödenecek tutarı sıfır olan sipariş kabul edilmez.

**Payment** (Gateway'e açık değildir)

| İşlem | Adres | Yetki |
|---|---|---|
| Ödeme al: `{ "orderId", "orderCode", "buyerId", "amount" }` | `POST api/v1/payments` | giriş |

Sahte sağlayıcı yalnızca Development'ta çalışır. Aynı istek tekrar gelirse aynı ödeme döner (`201`, sonra `200`); aynı
sipariş farklı tutarla gelirse `409`.

## Test

```bash
dotnet test
```

**Elle test:** Önce `Keycloak.http`'deki `mert` ve `adminuser` isteklerini çalıştır. Swagger'da *Authorize* butonuna
token'ı `Bearer` yazmadan yapıştır; her serviste örnek `.http` dosyaları da vardır. Örnek akış:

1. `adminuser`: kategori oluştur.
2. `mert`: kurs oluştur.
3. `adminuser`: kupon oluştur.
4. `mert`: kursu sepete ekle, kuponu uygula, sipariş ver.

## Kod yapısı ve kurallar

```
Catalog.API/Features/<Kaynak>/<Özellik>/   örn. Courses/Create/
    CreateCourseCommand.cs           istek
    CreateCourseCommandHandler.cs    iş mantığı
    CreateCourseCommandValidator.cs  FluentValidation kuralları
    CreateCourseEndpoint.cs          HTTP route'u ve yetkisi
```

- Handler'lar `ServiceResult` / `ServiceResult<T>` döner, endpoint'ler `.ToResult()` ile HTTP cevabına çevirir.
- `ValidationBehavior` handler'dan önce validator'ları çalıştırır, hata varsa `400` döner.
- Sepet mantığı `BasketData` modelinde, sipariş kuralları `Order.Domain`'de durur.
- Commit mesajları: `feat:`, `fix:`, `chore:`, `refactor:` önekleri, İngilizce.

## Bilinen eksikler ve sıradakiler

- Payment kullanıcı token'ını da kabul ediyor; yalnızca `order.api`'ye açılacak.
- Sipariş sonrası sepet temizlenmiyor (RabbitMQ / MassTransit ile yapılacak).
- Ödenmemiş siparişleri iptal eden iş ve sipariş listeleme/getirme uçları yok.
- Kuponda kullanım limiti, pasife alma ve listeleme yok; `GET discounts/{code}` için hız sınırı yok.
- Çok yüksek oranlı bir kupon çok ucuz bir kursta tutarı 0'a yuvarlayabilir; sipariş bu durumda reddedilir.
- File.API dönen görsel adresini kendisine gelen isteğin adresinden üretir; Gateway arkasında ayarlanması gerekir.
- Kayıt/giriş ekranı (Razor web uygulaması) henüz yok.
