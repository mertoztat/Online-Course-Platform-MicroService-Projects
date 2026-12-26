# Online Kurs Platformu — .NET 8 Mikroservisleri

[English](README.md) | **Türkçe**

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Keycloak](https://img.shields.io/badge/Keycloak-OAuth%202.0%20%2F%20OIDC-4D4D4D?logo=keycloak&logoColor=white)
![YARP](https://img.shields.io/badge/API%20Gateway-YARP-0078D4)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-8-47A248?logo=mongodb&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-7-DC382D?logo=redis&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)

Online kurs satışı yapan bir mağazanın backend'i: bir API gateway arkasında bağımsız servisler. Kullanıcı kursları
inceler, sepete ekler, kupon uygular ve sipariş verir; her adımda kimlik doğrulama ve yetkilendirme Keycloak ile yapılır.

## Öne çıkanlar

- **Ayrı ayrı çalışan yedi uygulama**: bir gateway ve altı servis; her servis kendi verisinin sahibi.
- **Katmanlı güvenlik**: hem gateway hem de her servis JWT'yi kendisi doğrular (imza, audience, issuer, süre). Erişim
  role ve kaydın sahibine göre belirlenir.
- **Fiyatı sunucu belirler**: istemci yalnızca kurs id'si ve kupon kodu gönderir; fiyat ve indirim oranı o verinin sahibi
  olan servisten okunur.
- **Sipariş için alan modeli**: Clean Architecture; kendi kurallarını uygulayan sipariş aggregate'i, PostgreSQL üzerinde
  iyimser eşzamanlılık ve tekrar edilebilir (idempotent) ödeme isteği.
- Servislerde **vertical slice ve CQRS** (MediatR): her özellik kendi klasöründe.
- **Tekrarlanabilir ortam**: Docker Compose ve kod olarak tutulan Keycloak realm'i.

## Mimari

```mermaid
flowchart LR
    client["İstemci"] --> gateway["API Gateway<br/>(YARP)"]
    client -. "token alır" .-> keycloak["Keycloak"]

    gateway --> catalog["Catalog"]
    gateway --> basket["Basket"]
    gateway --> discount["Discount"]
    gateway --> files["File"]
    gateway --> order["Order"]

    basket -- "fiyat" --> catalog
    basket -- "indirim oranı" --> discount
    order -- "sepet" --> basket
    order -- "ödeme" --> payment["Payment"]

    catalog --- mongoCatalog[("MongoDB")]
    discount --- mongoDiscount[("MongoDB")]
    basket --- redis[("Redis")]
    order --- postgres[("PostgreSQL")]
    files --- disk[("Volume")]
```

### Sipariş akışı

```mermaid
sequenceDiagram
    actor Kullanici as Kullanıcı
    participant Keycloak
    participant Gateway
    participant Order
    participant Basket
    participant Payment

    Kullanici->>Keycloak: giriş yapar
    Keycloak-->>Kullanici: access token (JWT)
    Kullanici->>Gateway: token ile POST /api/v1/orders
    Gateway->>Order: doğrulanan isteği iletir
    Order->>Basket: sepeti okur (aynı token)
    Basket-->>Order: kalemler ve indirim oranı
    Order->>Order: kuralları uygular, WaitingForPayment olarak kaydeder
    Order->>Payment: ödeme ister (aynı token)
    Payment-->>Order: ödeme id'si
    Order->>Order: Paid olarak işaretler
    Order-->>Kullanici: 201 Created
```

## Servisler

| Servis | Görevi | Veri | Port (Docker) |
|---|---|---|---|
| Gateway | Tek giriş noktası, kimlik doğrulama | - | 5007 |
| Catalog | Kategoriler ve kurslar | MongoDB | 5001 |
| Basket | Her kullanıcının sepeti ve kuponu | Redis | 5002 |
| Discount | Kupon kodları | MongoDB | 5003 |
| File | Görsel yükleme ve sunma | Volume | 5004 |
| Order | Sipariş oluşturma, sipariş geçmişi ve sipariş kuralları | PostgreSQL | 5005 |
| Payment | Ödeme (sahte sağlayıcı) | Bellek | 5006 |

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Çalışma ortamı ve API | .NET 8, ASP.NET Core Minimal API, API versiyonlama, Swagger |
| Desenler | Vertical slice, MediatR ile CQRS, Clean Architecture ve DDD (Order), Repository ve Unit of Work |
| Veri | EF Core 8 (PostgreSQL ve MongoDB sağlayıcıları), Redis |
| İletişim | Refit ile HTTP, YARP reverse proxy |
| Güvenlik | Keycloak 26, OAuth 2.0 / OpenID Connect, JWT bearer, policy tabanlı yetkilendirme |
| Kalite | FluentValidation, AutoMapper, xUnit |
| Operasyon | Docker, Docker Compose |

## Hızlı başlangıç

Docker ve .NET 8 SDK gerekir.

```bash
git clone https://github.com/mertoztat/.Net-Microservice-project.git microservice-project
cd microservice-project

# 1. rastgele şifre ve client secret'larıyla .env oluştur
awk -F= '/^[A-Z_]+=$/ { cmd = "openssl rand -hex 16"; cmd | getline value; close(cmd); print $1 "=" value; next } { print }' .env.example > .env

# 2. her şeyi derle ve başlat (Keycloak realm'i ilk açılışta yüklenir)
docker compose up -d --build

# 3. sipariş veritabanını oluştur
source .env
dotnet tool restore
PostgresOptions__ConnectionString="Host=localhost;Port=27036;Database=order-db;Username=$POSTGRES_USERNAME;Password=$POSTGRES_PASSWORD" \
  dotnet ef database update --project Order.Infrastructure --startup-project Order.API
```

### Deneme

Keycloak ilk açılışta birkaç saniye ister. Sonra token alıp gateway'e istek at (`jq` gerekir):

```bash
source .env
TOKEN=$(curl -s http://localhost:8180/realms/tenant/protocol/openid-connect/token \
  -d grant_type=password -d client_id=web -d client_secret="$WEB_CLIENT_SECRET" \
  -d username=adminuser -d password=password | jq -r .access_token)

curl -i -X POST http://localhost:5007/api/v1/categories \
  -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" \
  -d '{"name":"Yazilim"}'
```

Aynı istek token olmadan `401`, `mert`'in token'ıyla `403` döner.

Her serviste `http://localhost:<port>/swagger` adresinde Swagger vardır: **Authorize** butonuna token'ı yapıştır.

| Demo kullanıcısı | Şifre | Rol |
|---|---|---|
| `mert` | `password` | - |
| `adminuser` | `password` | `admin` |

Demo kullanıcıları ve Keycloak'ın `start-dev` modu yalnızca yerel geliştirme içindir.

## Güvenlik modeli

| İşlem | Kim yapabilir |
|---|---|
| Gateway üzerinden her istek (görsel indirme hariç) | geçerli token'ı olan |
| Sepet ve sipariş | giriş yapmış kullanıcı, yalnızca kendi verisinde |
| Kategori ekleme, güncelleme, silme; kupon oluşturma; görsel silme | `admin` |
| Kurs güncelleme ve silme | sahibi ya da `admin` |

Ayrıntılar: [kimlik doğrulama ve yetkilendirme](docs/tr/authentication.md).

## Proje yapısı

```
Gateway.API/              reverse proxy
Catalog.API/              Features/<Kaynak>/<Özellik>/  (command, handler, validator, endpoint)
Basket.API/  Discount.API/  File.API/  Payment.API/
Order.API/                endpoint'ler
Order.Application/        kullanım senaryoları ve sözleşmeler
Order.Domain/             aggregate ve iş kuralları
Order.Infrastructure/     veritabanı ve diğer servislerin istemcileri
MicroService.Shared/      sonuç tipi, doğrulama, versiyonlama, Swagger, kimlik doğrulama
keycloak/import/          kod olarak realm
```

## Testler

```bash
dotnet test
```

155 birim testi sipariş alan modelini ve sipariş senaryolarını kapsar.

## Yol haritası

- [x] Kendi veritabanı olan servisler ve API gateway
- [x] Keycloak ile kimlik doğrulama, role ve sahipliğe göre yetkilendirme
- [x] Fiyat ve indirimin sunucuda hesaplanması
- [x] Sipariş geçmişi: kullanıcının kendi siparişleri için sayfalı liste ve detay
- [x] Kod olarak Keycloak realm'i ve Docker ortamı
- [ ] RabbitMQ / MassTransit ile mesajlaşma (ödemeden sonra sepeti temizleme)
- [ ] Ödeme isteğinin yalnızca Order servisinden kabul edilmesi (client credentials)
- [ ] Ödenmemiş siparişleri iptal eden iş
- [ ] Kupon kullanım limiti ve yönetimi, hız sınırı
- [ ] Gateway arkasında herkese açık görsel adresleri
- [ ] Web uygulaması, CI hattı, diğer servislerin testleri, gözlemlenebilirlik

## Dokümantasyon

- [Yerel geliştirme](docs/tr/development.md)
- [Kimlik doğrulama ve yetkilendirme](docs/tr/authentication.md)
- [API referansı](docs/tr/api.md)
