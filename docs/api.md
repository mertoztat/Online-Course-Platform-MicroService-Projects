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
| Create a course | `POST api/v1/courses` (the caller becomes the owner) | user |
| Update / delete a course | `PUT api/v1/courses`, `DELETE api/v1/courses/{id}` | owner or `admin` |

## Basket

One basket per user.

| Action | Route | Access |
|---|---|---|
| Get / delete the basket | `GET`, `DELETE api/v1/basket` | user |
| Add a course: `{ "courseId" }` | `POST api/v1/basket/items` | user |
| Remove a course | `DELETE api/v1/basket/items/{courseId}` | user |
| Apply a coupon: `{ "coupon" }` / remove it | `POST`, `DELETE api/v1/basket/coupon` | user |

The course name, price and image come from Catalog and the discount rate from Discount.

## Discount

| Action | Route | Access |
|---|---|---|
| Create a coupon (`code` up to 10 characters, `rate` above 0 and below 100) | `POST api/v1/discounts` | `admin` |
| Get by code (unknown → `404`, expired → `400`) | `GET api/v1/discounts/{code}` | signed in |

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

`status` is `WaitingForPayment`, `Paid` or `Cancelled`. The order of another user answers `404`, like an unknown order.

## Payment

| Action | Route | Access |
|---|---|---|
| Charge: `{ "orderId", "orderCode", "buyerId", "amount" }` | `POST api/v1/payments` | signed in |

The mock provider runs in Development only. Repeating a request returns the same payment (`201`, then `200`); the same
order with another amount gets `409`.
