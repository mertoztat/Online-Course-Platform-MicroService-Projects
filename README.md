# MicroService Project

.NET 8 mikroservis projesi. Her servis kendi veritabanını kullanır, kod **vertical slice** mantığıyla özelliğe göre
klasörlenir (command/query, handler, validator, endpoint aynı klasörde).

| Servis | Görevi | Veritabanı |
|---|---|---|
| `Catalog.API` | Kategori ve kurs yönetimi | MongoDB |
| `Basket.API` | Kullanıcının sepeti ve kupon indirimi | Redis |
| `MicroService.Shared` | Ortak kod: `ServiceResult`, doğrulama pipeline'ı, API versiyonlama, Swagger | - |

Planlanan servisler: Discount, File, Order, Payment.

## Gereksinimler

- .NET SDK 8 (`global.json`)
- Docker (MongoDB, Redis ve arayüzleri için)

## Kurulum

### 1. `.env` dosyası

`.env.example` dosyasını `.env` olarak kopyala ve şifreleri doldur (`.env` git'e girmez):

```
MONGO_USERNAME=admin
MONGO_PASSWORD=...
REDIS_PASSWORD=...
REDIS_UI_USERNAME=admin
REDIS_UI_PASSWORD=...
```

### 2. Altyapıyı ayağa kaldır

```bash
docker compose up -d mongo.db.catalog mongo.db.catalog.ui redis.db.basket redis.db.basket.ui
```

| Servis | Adres |
|---|---|
| MongoDB | `localhost:27030` |
| Mongo Express (arayüz) | http://localhost:27032 |
| Redis | `localhost:6379` |
| Redis Commander (arayüz) | http://localhost:27033 |

### 3. Gizli bilgileri user-secrets'a ekle

Bağlantı dizeleri (şifre içerir) repoda tutulmaz. Servisleri Rider/`dotnet run` ile çalıştırmadan önce bir kez ekle,
`<...>` yerlerine `.env`'deki değerleri yaz:

```bash
dotnet user-secrets set "MongoOptions:ConnectionString" "mongodb://admin:<MONGO_PASSWORD>@localhost:27030/?authSource=admin" --project Catalog.API
dotnet user-secrets set "RedisOptions:ConnectionString" "localhost:6379,password=<REDIS_PASSWORD>" --project Basket.API
```

Bağlantı dizesi eksikse uygulama açılışta hata verir (`ValidateOnStart`).

## Çalıştırma

Rider'dan ya da terminalden:

```bash
dotnet run --project Catalog.API --launch-profile http   # http://localhost:5029
dotnet run --project Basket.API  --launch-profile http   # http://localhost:5288
```

Swagger: `/swagger` (sadece Development). **`https` profiliyle** açıyorsan Swagger'ı da `https://localhost:7195/swagger`
(Catalog) ya da `https://localhost:7106/swagger` (Basket) adresinden aç, `http` adresinden açarsan istekler
https'e yönlendirilir ve tarayıcıda `Failed to fetch` hatası alırsın.

Her şeyi Docker içinde çalıştırmak için: `docker compose up -d --build` (Catalog `5001`, Basket `5002` portundan açılır).

Örnek istekler için `Catalog.API/Catalog.API.http` ve `Basket.API/Basket.API.http` dosyalarına bak.

## API

Tüm adresler versiyonludur: `api/v1/...`. Versiyonsuz istek 404 döner.

**Catalog**

| | Adres |
|---|---|
| Kategori | `GET/POST/PUT api/v1/categories`, `GET/DELETE api/v1/categories/{id}` |
| Kurs | `GET/POST/PUT api/v1/courses`, `GET/DELETE api/v1/courses/{id}`, `GET api/v1/courses/user/{userId}` |

**Basket** (şimdilik tek sabit test kullanıcısı için çalışır)

| | Adres |
|---|---|
| Sepeti getir | `GET api/v1/basket` |
| Kurs ekle / sil | `POST api/v1/basket/items`, `DELETE api/v1/basket/items/{courseId}` |
| Sepeti sil | `DELETE api/v1/basket` |
| Kupon uygula / kaldır | `POST api/v1/basket/coupon`, `DELETE api/v1/basket/coupon` |

## Kod yapısı ve kurallar

```
Catalog.API/Features/<Kaynak>/<Özellik>/   örn. Courses/Create/
    CreateCourseCommand.cs           istek
    CreateCourseCommandHandler.cs    iş mantığı
    CreateCourseCommandValidator.cs  FluentValidation kuralları
    CreateCourseEndpoint.cs          HTTP route'u
```

- **Sonuç tipi:** Handler'lar `ServiceResult` / `ServiceResult<T>` döner (`SuccessAsOk`, `SuccessAsNoContent`, `Error`...),
  endpoint'ler `.ToResult()` ile HTTP cevabına çevirir.
- **Doğrulama:** `ValidationBehavior` handler'dan önce validator'ları çalıştırır, hata varsa 400 döner.
- **Versiyonlama:** `app.MapVersionedGroup("Courses")` → `api/v1/courses` (`MicroService.Shared`).
- **Sepet mantığı** (toplamlar, kupon, yuvarlama) `BasketData` modelinde durur, handler'larda ve mapper'da değil.
  Sepet okuma/yazma `IBasketStore` üzerinden yapılır.
- **Commit mesajları:** `feat:`, `fix:`, `chore:`, `refactor:` önekleri.

## Bilinen eksikler

- Kimlik doğrulama yok, sepetin kullanıcısı sabit (`BasketConst.TestUserId`).
- Kuponun indirim oranını ve kurs fiyatını şimdilik istemci gönderiyor, Discount servisi/Catalog doğrulaması gelince
  sunucudan alınacak.
- Otomatik test projesi yok.
