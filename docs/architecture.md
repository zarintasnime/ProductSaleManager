# Architecture

## Request path

```
Angular component
      │  reads signals, calls commands
      ▼
ProductStore              (signals: items, loading, search, filter, sort)
      │
      ▼
ProductApiService         (one method per endpoint, no state)
      │
      ▼  HTTP  ── apiErrorInterceptor normalises every failure ──┐
      │                                                          │
ProductsController        (HTTP translation only)                │
      │                                                          │
      ▼                                                          │
IProductService           (business rules, EF Core, validation)   │
      │                                                          │
      ├── IFileStorage         (disk I/O, upload validation)      │
      ├── ProductMapper        (entity → DTO)                     │
      └── ProductDbContext     (EF Core → SQL Server)             │
                                                                  │
ExceptionHandlingMiddleware ──────────────────────────────────────┘
```

## Client

### Zoneless change detection

The app ships without `zone.js`. Nothing schedules change detection implicitly, so **every
piece of mutable state is a signal**. That is why `ProductStore` exposes `signal`/`computed`
rather than plain fields, and why no component calls `ChangeDetectorRef.detectChanges()`.

### Folders

| Folder | Rule |
|---|---|
| `core/` | Singletons: models, HTTP services, the store, interceptors. Imported by anything. |
| `shared/` | Presentational components and pipes with no feature knowledge. |
| `features/` | Routed pages plus the components only that feature uses. |

A feature may import from `core` and `shared`. Nothing imports from a feature except the
router, through `loadComponent`.

### State

`ProductStore` is the only place that knows how product data is fetched and cached.

- **Read model** — `products`, `visibleProducts`, `loading`, `error`, `stats`, `bestSellers`,
  `recentSales`. All read-only signals or `computed`.
- **Commands** — `load`, `loadStats`, `create`, `update`, `remove`, `uploadImage`,
  `removeImage`, plus the `setSearch` / `setFilter` / `setSort` view-state setters.
- **Caching** — `load()` is a no-op once data has arrived. `load(true)` forces a refetch, and
  `invalidate()` drops the cache.
- **Optimistic delete** — `remove()` takes the product out of the list immediately and puts
  it back if the API rejects the call.

Search, filter and sort are pure `computed` derivations. Typing in the search box never hits
the network.

### Error handling

`apiErrorInterceptor` converts `HttpErrorResponse` into an `AppError` with a message that is
already safe to show a user — including the offline case (`status === 0`). Components never
inspect HTTP status codes.

## Server

### Layers

| Folder | Responsibility |
|---|---|
| `Controllers/` | Route, model-bind, return a status code. No logic. |
| `Contracts/` | Request and response records. Entities never cross the wire. |
| `Domain/` | Entities and the two exception types the middleware understands. |
| `Persistence/` | `DbContext`, `IEntityTypeConfiguration` classes, deterministic seed data. |
| `Services/` | `ProductService` (rules), `LocalFileStorage` (disk), `ImageUrlResolver` (URLs). |
| `Mapping/` | Entity → DTO, including the absolute `pictureUrl`. |
| `Middleware/` | One exception filter producing one error envelope. |
| `Extensions/` | `AddPersistence`, `AddApplicationServices`, `AddApiBehaviour`, `AddCorsPolicy`, `AddSwaggerDocumentation`. |
| `Options/` | `FileStorageOptions`, `ClientCorsOptions` bound from configuration. |

`Program.cs` stays under 40 lines because every registration group lives in an extension
method.

### Sale reconciliation

`PUT /api/products/{id}` replaces the sale collection in a single call:

1. Sale ids present in the database but missing from the request are **deleted**.
2. Sale ids present in both are **updated** in place.
3. Lines with no `saleId` are **inserted**.

This keeps the client simple: it sends the rows currently on screen and the server works out
the difference.

### File storage

`LocalFileStorage` writes to `wwwroot/{FileStorage:Folder}` and:

- rejects anything outside the configured content types, extensions and size limit,
- generates its own file name (`Guid`), so a hostile client cannot traverse the path,
- runs `Path.GetFileName()` before deleting, in case a bad value reached the database,
- swallows `IOException` on delete so a locked file never blocks the business operation.

Swapping it for blob or S3 storage means writing one new `IFileStorage` and changing a single
line in `ServiceCollectionExtensions`.

### Seed data

Seeding uses `HasData` with **hard-coded** values. A randomised seed (the common shortcut)
makes EF Core believe the model changed on every run and produces an endless stream of
migrations — plus foreign keys that point at rows which were never inserted.
