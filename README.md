# Shelf — Product & Sale Manager

A full-stack inventory app for a small electronics shop: manage a product catalogue, record
the sale lines behind each product, upload product images, and watch the turnover numbers
update on a dashboard.

**Angular 21 (standalone, zoneless, signals) · ASP.NET Core 8 Web API · EF Core · SQL Server**

---

## What it does

| | |
|---|---|
| **Catalogue** | Search, filter by price status, sort by name / price / units sold |
| **Products** | Create, edit and delete products with full client- and server-side validation |
| **Sale history** | Add and remove sale lines inline; the API reconciles inserts, updates and deletes in one request |
| **Images** | Drag-and-drop upload with type and size checks; old files are cleaned off disk automatically |
| **Dashboard** | Server-computed metrics, a turnover leaderboard and the latest sales |
| **Theme** | Dark and light, remembered across sessions, applied before first paint |

---

## Stack and why

| Layer | Choice | Reason |
|---|---|---|
| UI | Angular 21 standalone components | No NgModules; every route is lazily loaded |
| Change detection | Zoneless + signals | The project ships without `zone.js`; all state flows through signals |
| State | A single signal-backed `ProductStore` | Components read signals and call commands — they never touch `HttpClient` |
| Forms | Typed reactive forms with a `FormArray` | Sale lines are a genuine dynamic collection |
| HTTP | Functional interceptor | Every failure is normalised into one `AppError` shape |
| API | Controller → service → EF Core | Controllers only translate HTTP; rules live in `ProductService` |
| Contracts | Explicit request/response DTOs | Entities never leave the API, so no circular-reference JSON |
| Errors | Custom middleware | One JSON error envelope for validation, 404s and unhandled faults |
| Styling | Hand-written CSS design system | No UI framework — tokens, a shelf-tag motif and two themes |

---

## Getting started

### Prerequisites

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/) and npm
- SQL Server LocalDB (installed with Visual Studio) **or** any SQL Server instance

### 1. Run the API

```bash
cd server/ProductSaleApi
dotnet restore
dotnet run
```

The API listens on **http://localhost:5113** and opens Swagger at
**http://localhost:5113/swagger**.

Migrations are applied automatically on startup, so the database is created and seeded with
6 products and 14 sale lines the first time you run it. No manual `database update` step.

Using a different SQL Server? Change `ConnectionStrings:Default` in
`server/ProductSaleApi/appsettings.json`:

```json
"Default": "Server=localhost;Database=ProductSaleDb;Trusted_Connection=True;TrustServerCertificate=True"
```

### 2. Run the client

```bash
cd client
npm install
npm start
```

Open **http://localhost:4200**.

The client reads its API address from `src/environments/environment.development.ts`. CORS is
already configured on the server for `http://localhost:4200` (see the `Cors` section of
`appsettings.json`).

---

## API

Base URL: `http://localhost:5113/api/products`

| Method | Route | Purpose |
|---|---|---|
| `GET` | `/api/products?search=&onSale=` | List products with their sale history |
| `GET` | `/api/products/stats` | Aggregated dashboard metrics |
| `GET` | `/api/products/{id}` | One product with its sale history |
| `POST` | `/api/products` | Create a product and its initial sale lines |
| `PUT` | `/api/products/{id}` | Update a product; sale lines are reconciled |
| `DELETE` | `/api/products/{id}` | Delete a product, its sales and its image file |
| `POST` | `/api/products/{id}/image` | Upload or replace the image (`multipart/form-data`, field `file`) |
| `DELETE` | `/api/products/{id}/image` | Remove the image and delete the file |

`server/ProductSaleApi/ProductSaleApi.http` holds ready-to-run requests for every endpoint.
Full request/response shapes are in [`docs/api.md`](docs/api.md).

Every failure returns the same envelope:

```json
{
  "status": 400,
  "title": "Validation failed",
  "message": "One or more fields are invalid.",
  "errors": { "productName": ["Product name must be 2-80 characters."] },
  "traceId": "0HN7..."
}
```

---

## Project layout

```
ProductSaleManager/
├─ client/                          Angular application
│  └─ src/
│     ├─ styles/                    tokens.css · base.css · components.css
│     ├─ environments/              dev and production API addresses
│     └─ app/
│        ├─ core/                   models · services · state · interceptors
│        ├─ shared/                 reusable components and pipes
│        ├─ features/               dashboard · products · not-found
│        ├─ app.ts / .html / .css    application shell
│        ├─ app.routes.ts           lazy routes
│        └─ app.config.ts           providers
│
├─ server/
│  └─ ProductSaleApi/
│     ├─ Controllers/               HTTP surface only
│     ├─ Contracts/                 request and response DTOs
│     ├─ Domain/                    entities and domain exceptions
│     ├─ Persistence/               DbContext, entity configurations, seed data
│     ├─ Services/                  business rules and file storage
│     ├─ Mapping/                   entity → DTO
│     ├─ Middleware/                global exception handling
│     ├─ Extensions/                DI registration grouped by concern
│     ├─ Options/                   strongly typed configuration
│     └─ Migrations/                EF Core schema and seed
│
└─ docs/                            architecture.md · api.md
```

Every Angular component keeps its logic, template and styles in three separate files.

---

## Design notes

The interface borrows from the thing it manages: a retail shelf.

- **Palette** — deep petrol ground, marigold for anything actionable, raspberry reserved for
  the on-sale flag, mint for units sold. Both themes share the same accent tokens.
- **Type** — Bricolage Grotesque for headings, Figtree for the interface, DM Mono for every
  number so prices and quantities line up in a column.
- **Signature** — the die-cut price tag with a notch and a punch hole, hanging off the corner
  of each product image, exactly where a shelf label sits in a shop.
- **Charts** — the bars on each card are the product's real sale lines, oldest to newest, not
  decoration.
- Keyboard focus is visible everywhere, and `prefers-reduced-motion` disables every animation.

---

## Troubleshooting

**"Cannot reach the API. Start the server and try again."**
The client is running but the API is not. Start it with `dotnet run` from
`server/ProductSaleApi`.

**Migration fails on startup**
The connection string cannot reach SQL Server. Check `ConnectionStrings:Default` in
`appsettings.json`. To start over: `dotnet ef database drop` then `dotnet run`.

**Images show a placeholder**
The API serves images from `wwwroot/Pictures` as static files. Confirm the six seed images
are present and that `http://localhost:5113/Pictures/macbook-air-m1.jpg` loads in a browser.

**`NG0908: Angular requires Zone.js`**
This app is built zoneless. If your Angular version still expects zones, add
`provideZonelessChangeDetection()` to the providers in `src/app/app.config.ts`.

---

## Possible next steps

- Authentication with JWT and role-based authorisation
- Unit tests (xUnit for the service layer, Vitest for the store)
- Pagination once the catalogue outgrows a single request
- Docker Compose for SQL Server plus both apps

---

## License

MIT — see [LICENSE](LICENSE).
