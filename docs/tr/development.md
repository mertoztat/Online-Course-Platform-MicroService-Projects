# Yerel geliştirme

[← README](../../README.tr.md) | [English](../development.md)

Altyapı Docker'da, uygulamalar Rider'dan ya da terminalden çalışır; böylece debug edebilirsin.

## 1. Altyapı

`.env`'i [hızlı başlangıçtaki](../../README.tr.md#hızlı-başlangıç) gibi oluştur, sonra:

```bash
docker compose up -d keycloak mongo.db.catalog mongo.db.discount redis.db.basket postgres.db.order rabbitmq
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
| RabbitMQ / yönetim arayüzü | `localhost:5672` / http://localhost:15672 |
| Adminer (PostgreSQL arayüzü) | http://localhost:27037 |

## 2. User-secrets

Şifre içeren bağlantı dizeleri repoda tutulmaz. `<...>` yerlerine `.env`'deki değerleri yaz:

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

Eksik ayar varsa uygulama açılışta durur.

## 3. Sipariş veritabanı

```bash
dotnet tool restore
dotnet ef database update --project Order.Infrastructure --startup-project Order.API
```

## 4. Çalıştırma

```bash
dotnet run --project Gateway.API  --launch-profile http   # http://localhost:5140
dotnet run --project Catalog.API  --launch-profile http   # http://localhost:5029/swagger
dotnet run --project Basket.API   --launch-profile http   # http://localhost:5288/swagger
dotnet run --project Discount.API --launch-profile http   # http://localhost:5100/swagger
dotnet run --project File.API     --launch-profile http   # http://localhost:5110/swagger
dotnet run --project Order.API    --launch-profile http   # http://localhost:5120/swagger
dotnet run --project Payment.API  --launch-profile http   # http://localhost:5130/swagger
```

## 5. İstek dosyaları

Token'ları `Keycloak.http` alır, Payment dışındaki her servisin de kendi `.http` dosyası vardır (JetBrains HTTP client, ortam `dev`).
Secret'lar repo kökündeki `http-client.private.env.json` dosyasından okunur (git'e girmez). Değerler `.env`'dekilerle
aynıdır:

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

Önce `mert` ve `adminuser` isteklerini çalıştır; diğer dosyalar onların sakladığı token'ları kullanır. Payment yalnızca
`order.api` client'ının token'ını kabul eder.

## Kurallar

- Her özellik kendi klasöründe: istek, handler, validator ve endpoint birlikte.
- Handler'lar `ServiceResult` / `ServiceResult<T>` döner; endpoint'ler `.ToResult()` ile HTTP cevabına çevirir.
- `ValidationBehavior` handler'dan önce validator'ları çalıştırır, hata varsa `400` döner.
- Mesajlar `MicroService.Bus` içinde, consumer'lar servisin `Consumers/` klasöründe durur. Bir mesajı başka bir servisle
  paylaşan consumer sınıfının adı farklı olmalıdır, çünkü kuyruk adı sınıf adından üretilir.
- Sepet mantığı `BasketData` modelinde, sipariş kuralları `Order.Domain`'de durur.
- Commit mesajları `feat:`, `fix:`, `chore:`, `docs:`, `refactor:` önekli ve İngilizcedir.
