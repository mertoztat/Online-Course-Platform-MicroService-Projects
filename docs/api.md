# API reference

[← README](../README.md) | [Türkçe](tr/api.md)

Routes are versioned (`api/v1/...`). Below, **signed in** = any valid token, **user** = the `user` policy. The gateway
exposes every route except Payment.

## Catalog

| Action | Route | Access |
|---|---|---|
| List / get categories | `GET api/v1/categories`, `GET api/v1/categories/{id}` | signed in |
| Create / update / delete a category | `POST`, `PUT api/v1/categories`, `DELETE api/v1/categories/{id}` | `admin` |
| List / get courses | `GET api/v1/courses`, `GET api/v1/courses/{id}` | signed in |
| Courses of a user | `GET api/v1/courses/user/{userId}` | that user or `admin` |
| Create a course, `multipart/form-data` (the caller becomes the owner) | `POST api/v1/courses` | user |
| Update / delete a course | `PUT api/v1/courses`, `DELETE api/v1/courses/{id}` | owner or `admin` |

The fields of a new course are `name`, `description`, `price`, `categoryId` and an optional `picture` (jpg, jpeg, png,
webp; up to 5 MB). The picture is saved by the File service after the answer, so `imageUrl` appears a moment later. An update without `imageUrl` keeps the picture.

## Basket

One basket per user.

| Action | Route | Access |
|---|---|---|
| Get / delete the basket | `GET`, `DELETE api/v1/basket` | user |
| Add a course: `{ "courseId" }` | `POST api/v1/basket/items` | user |
| Remove a course | `DELETE api/v1/basket/items/{courseId}` | user |
| Apply a coupon: `{ "coupon" }` / remove it | `POST`, `DELETE api/v1/basket/coupon` | user |

The course name, price and image come from Catalog and the discount rate from Discount. The basket is deleted after a
paid order.

## Discount

| Action | Route | Access |
|---|---|---|
| Create a coupon: `{ "code", "rate", "userId", "expired" }` (`code` up to 10 characters, `rate` above 0 and below 100) | `POST api/v1/discounts` | `admin` |
| Get by code (unknown or of another user → `404`; expired or already used → `400`) | `GET api/v1/discounts/{code}` | signed in |

Without `userId` the code is a campaign coupon that everyone may use. A user can use a code once; it counts when the
order is paid. Every paid order gives its buyer a new 10% coupon for one month. There is no endpoint that lists coupons.

## File

| Action | Route | Access |
|---|---|---|
| Upload an image (`multipart/form-data`, field `file`; jpg, jpeg, png, webp; up to 5 MB) | `POST api/v1/files` | user |
| Delete an image | `DELETE api/v1/files/{fileName}` | `admin` |
| Show an image | `GET /files/{fileName}` | public |

The server generates the file name.

## Order

| Action | Route | Access |
|---|---|---|
| Create an order: `{ "address": { "line", "district", "city", "zipCode" } }` | `POST api/v1/orders` | user |
| List own orders, newest first (`page` from 1, `pageSize` 1-50, default 20) | `GET api/v1/orders` | user |
| Get one own order with its items and address | `GET api/v1/orders/{id}` | user |

Items are read from the basket → the order is saved as `WaitingForPayment` → Payment is asked to charge → it becomes
`Paid`. An order with nothing to pay is refused.

If the payment can't be confirmed the answer is `502` with `orderId` and `orderCode`, and the order stays
`WaitingForPayment`.

A background job asks Payment about waiting orders and marks the charged ones as `Paid`.

`status` is `WaitingForPayment`, `Paid` or `Cancelled`. The order of another user answers `404`, like an unknown order.

## Payment

| Action | Route | Access |
|---|---|---|
| Charge: `{ "orderId", "orderCode", "buyerId", "amount" }` | `POST api/v1/payments` | Order service |
| Payment of an order (none → `404`) | `GET api/v1/payments/by-order/{orderId}` | Order service |

The mock provider runs in Development only. Repeating a request returns the same payment (`201`, then `200`); the same
order with another amount gets `409`.
