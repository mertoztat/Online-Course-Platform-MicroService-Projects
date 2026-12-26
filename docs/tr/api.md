# API referansı

[← README](../../README.tr.md) | [English](../api.md)

Adresler versiyonludur (`api/v1/...`). Aşağıda **giriş** = geçerli herhangi bir token, **kullanıcı** = `user` policy'si.
Gateway, Payment dışındaki bütün adresleri açar.

## Catalog

| İşlem | Adres | Yetki |
|---|---|---|
| Kategori listele / getir | `GET api/v1/categories`, `GET api/v1/categories/{id}` | giriş |
| Kategori ekle / güncelle / sil | `POST`, `PUT api/v1/categories`, `DELETE api/v1/categories/{id}` | `admin` |
| Kurs listele / getir | `GET api/v1/courses`, `GET api/v1/courses/{id}` | giriş |
| Kullanıcının kursları | `GET api/v1/courses/user/{userId}` | kendisi ya da `admin` |
| Kurs ekle | `POST api/v1/courses` (sahibi isteği atan olur) | kullanıcı |
| Kurs güncelle / sil | `PUT api/v1/courses`, `DELETE api/v1/courses/{id}` | sahibi ya da `admin` |

## Basket

Her kullanıcının tek bir sepeti vardır.

| İşlem | Adres | Yetki |
|---|---|---|
| Sepeti getir / sil | `GET`, `DELETE api/v1/basket` | kullanıcı |
| Kurs ekle: `{ "courseId" }` | `POST api/v1/basket/items` | kullanıcı |
| Kurs çıkar | `DELETE api/v1/basket/items/{courseId}` | kullanıcı |
| Kupon uygula: `{ "coupon" }` / kaldır | `POST`, `DELETE api/v1/basket/coupon` | kullanıcı |

Kursun adı, fiyatı ve görseli Catalog'dan, indirim oranı Discount'tan gelir.

## Discount

| İşlem | Adres | Yetki |
|---|---|---|
| Kupon oluştur (`code` en fazla 10 karakter, `rate` 0'dan büyük ve 100'den küçük) | `POST api/v1/discounts` | `admin` |
| Koda göre getir (yok → `404`, süresi dolmuş → `400`) | `GET api/v1/discounts/{code}` | giriş |

## File

| İşlem | Adres | Yetki |
|---|---|---|
| Görsel yükle (`multipart/form-data`, alan adı `file`; jpg, jpeg, png, webp; en fazla 5 MB) | `POST api/v1/files` | kullanıcı |
| Görsel sil | `DELETE api/v1/files/{fileName}` | `admin` |
| Görseli göster | `GET /files/{fileName}` | herkese açık |

Dosya adını sunucu üretir.

## Order

| İşlem | Adres | Yetki |
|---|---|---|
| Sipariş oluştur: `{ "address": { "line", "district", "city", "zipCode" } }` | `POST api/v1/orders` | kullanıcı |
| Kendi siparişlerini listele, yeniden eskiye (`page` 1'den başlar, `pageSize` 1-50, varsayılan 20) | `GET api/v1/orders` | kullanıcı |
| Kendi siparişini kalemleri ve adresiyle getir | `GET api/v1/orders/{id}` | kullanıcı |

Kalemler sepetten okunur → sipariş `WaitingForPayment` olarak kaydedilir → Payment'tan ödeme istenir → `Paid` olur.
Ödenecek tutarı sıfır olan sipariş kabul edilmez.

Ödeme doğrulanamazsa cevap `orderId` ve `orderCode` ile birlikte `502` olur, sipariş `WaitingForPayment` durumunda
kalır.

`status` değeri `WaitingForPayment`, `Paid` ya da `Cancelled` olur. Başkasının siparişi, olmayan sipariş gibi `404` döner.

## Payment

| İşlem | Adres | Yetki |
|---|---|---|
| Ödeme al: `{ "orderId", "orderCode", "buyerId", "amount" }` | `POST api/v1/payments` | giriş |

Sahte sağlayıcı yalnızca Development'ta çalışır. Aynı istek tekrar gelirse aynı ödeme döner (`201`, sonra `200`); aynı
sipariş farklı tutarla gelirse `409`.
