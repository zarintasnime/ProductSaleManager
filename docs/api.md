# API reference

Base URL: `http://localhost:5113`
Interactive docs: `http://localhost:5113/swagger`

All bodies are JSON unless noted. `size` is a number: `1` Small, `2` Medium, `3` Large.

---

## `GET /api/products`

Returns every product with its sale history, newest sale first.

**Query parameters**

| Name | Type | Description |
|---|---|---|
| `search` | string | Case-insensitive product name filter |
| `onSale` | boolean | `true` for discounted items only, `false` for regular-price only |

**200 OK**

```json
[
  {
    "productId": 1,
    "productName": "MacBook Air 13\" M1",
    "price": 114900.00,
    "size": 1,
    "picture": "macbook-air-m1.jpg",
    "pictureUrl": "http://localhost:5113/Pictures/macbook-air-m1.jpg",
    "onSale": true,
    "totalUnitsSold": 74,
    "lastSaleDate": "2026-06-21T00:00:00",
    "sales": [
      { "saleId": 3, "date": "2026-06-21T00:00:00", "quantity": 31 },
      { "saleId": 2, "date": "2026-03-02T00:00:00", "quantity": 25 },
      { "saleId": 1, "date": "2026-01-14T00:00:00", "quantity": 18 }
    ]
  }
]
```

---

## `GET /api/products/stats`

**200 OK**

```json
{
  "totalProducts": 6,
  "onSaleProducts": 3,
  "totalUnitsSold": 271,
  "inventoryValue": 484300.00,
  "averagePrice": 80716.67,
  "topSellingProduct": "HP Pavilion Gaming 15"
}
```

---

## `GET /api/products/{id}`

**200 OK** — a single product in the shape above.
**404 Not Found** — error envelope.

---

## `POST /api/products`

**Request**

```json
{
  "productName": "Aurora Ultrabook 13",
  "price": 89900,
  "size": 1,
  "onSale": true,
  "sales": [{ "date": "2026-07-11", "quantity": 12 }]
}
```

**201 Created** — the created product, with `Location` pointing at `GET /api/products/{id}`.
**400 Bad Request** — validation envelope.

New products start without an image; upload one with the image endpoint afterwards.

**Validation**

| Field | Rule |
|---|---|
| `productName` | required, 2–80 characters |
| `price` | greater than 0 |
| `size` | 1, 2 or 3 |
| `sales[].date` | required |
| `sales[].quantity` | at least 1 |

---

## `PUT /api/products/{id}`

Same body as create. Sale lines are reconciled:

- include a `saleId` to **update** that line,
- omit `saleId` to **insert** a new line,
- leave a line out entirely to **delete** it.

```json
{
  "productName": "MacBook Air 13\" M1",
  "price": 109900,
  "size": 1,
  "onSale": false,
  "sales": [
    { "saleId": 1, "date": "2026-01-14", "quantity": 20 },
    { "date": "2026-08-01", "quantity": 6 }
  ]
}
```

**200 OK** — the updated product. **400** / **404** — error envelope.

---

## `DELETE /api/products/{id}`

Deletes the product, its sale lines (cascade) and its image file.

**204 No Content** · **404 Not Found**

---

## `POST /api/products/{id}/image`

`multipart/form-data` with a single field named **`file`**.

- Allowed types: `image/jpeg`, `image/png`, `image/webp`
- Maximum size: 2 MB
- The previous image is deleted from disk once the new one is stored

**200 OK**

```json
{
  "fileName": "6f1c2a9e4b8d47f0a1c3e5d7b9f0a2c4.jpg",
  "url": "http://localhost:5113/Pictures/6f1c2a9e4b8d47f0a1c3e5d7b9f0a2c4.jpg"
}
```

**400 Bad Request** — wrong type, too large, or no file. **404** — unknown product.

---

## `DELETE /api/products/{id}/image`

Clears `picture` on the product and removes the file.

**200 OK** — the updated product. **404 Not Found**.

---

## Errors

Every failure uses one envelope:

```json
{
  "status": 400,
  "title": "Validation failed",
  "message": "One or more fields are invalid.",
  "errors": { "productName": ["Product name must be 2-80 characters."] },
  "traceId": "0HN7QK5C1J2P4:00000003"
}
```

| Status | Title | When |
|---|---|---|
| 400 | `Validation failed` | Model validation rejected the body |
| 400 | `Invalid request` | A business rule failed, e.g. an unsupported image type |
| 404 | `Not found` | The product does not exist |
| 500 | `Server error` | Unhandled fault — details are logged, not returned |
