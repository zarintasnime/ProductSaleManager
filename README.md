# Shelf — Product & Sale Manager

A full-stack product and sales management application for a small electronics shop.
The system provides a modern Angular frontend and an ASP.NET Core Web API for managing products, sale history, product images, and dashboard statistics.

**Angular 21 · ASP.NET Core 8 Web API · Entity Framework Core · SQL Server**

---

## Overview

Shelf is designed to manage a small product catalogue while keeping sales information and business metrics in one place.

The application includes:

* Product catalogue management
* Product creation, editing, and deletion
* Sale history management
* Product image upload and replacement
* Search, filtering, and sorting
* Dashboard statistics
* Dark and light themes
* RESTful ASP.NET Core Web API
* SQL Server persistence with Entity Framework Core

---

## Features

| Feature                | Description                                                     |
| ---------------------- | --------------------------------------------------------------- |
| **Product Catalogue**  | Browse, search, filter, and sort products                       |
| **Product Management** | Create, update, and delete products                             |
| **Sale History**       | Add, edit, and remove individual sale records                   |
| **Image Upload**       | Upload JPEG, PNG, or WebP product images up to 2 MB             |
| **Dashboard**          | View product statistics, top-selling products, and recent sales |
| **Validation**         | Client-side and server-side validation                          |
| **Error Handling**     | Consistent API error responses through global middleware        |
| **Theme Support**      | Persistent dark and light themes                                |
| **Responsive State**   | Angular Signals-based application state                         |
| **API Documentation**  | Swagger UI available during development                         |

---

## Tech Stack

### Frontend

| Technology                  | Usage                               |
| --------------------------- | ----------------------------------- |
| Angular 21                  | Frontend framework                  |
| Standalone Components       | Module-free Angular architecture    |
| Angular Signals             | Reactive state management           |
| Reactive Forms              | Product and dynamic sale-line forms |
| Functional HTTP Interceptor | Centralized API error handling      |
| Lazy Loading                | Route-level component loading       |
| TypeScript                  | Application logic                   |
| CSS                         | Custom design system and themes     |

### Backend

| Technology              | Usage                                             |
| ----------------------- | ------------------------------------------------- |
| ASP.NET Core 8          | REST Web API                                      |
| Entity Framework Core 8 | ORM and database access                           |
| SQL Server              | Relational database                               |
| Swagger / OpenAPI       | API documentation                                 |
| Data Annotations        | Request validation                                |
| Custom Middleware       | Global exception handling                         |
| Dependency Injection    | Service registration and application architecture |

---

## Application Architecture

```text
Angular Client
      │
      │ HTTP / JSON
      ▼
ASP.NET Core Web API
      │
      ▼
Product Service
      │
      ▼
Entity Framework Core
      │
      ▼
SQL Server
```

The backend follows a layered structure:

```text
Controller
   ↓
Service
   ↓
Entity Framework Core
   ↓
SQL Server
```

Controllers handle HTTP requests while business logic remains inside the service layer.

---

## Project Structure

```text
ProductSaleManager/
│
├── client/                         # Angular frontend
│   ├── public/
│   ├── src/
│   │   ├── app/
│   │   │   ├── core/
│   │   │   │   ├── interceptors/
│   │   │   │   ├── models/
│   │   │   │   ├── services/
│   │   │   │   └── state/
│   │   │   │
│   │   │   ├── features/
│   │   │   │   ├── dashboard/
│   │   │   │   ├── not-found/
│   │   │   │   └── products/
│   │   │   │
│   │   │   ├── shared/
│   │   │   │   ├── components/
│   │   │   │   └── pipes/
│   │   │   │
│   │   │   ├── app.config.ts
│   │   │   ├── app.routes.ts
│   │   │   └── app.ts
│   │   │
│   │   ├── environments/
│   │   └── styles/
│   │
│   ├── angular.json
│   ├── package.json
│   └── package-lock.json
│
├── server/                         # ASP.NET Core Web API
│   ├── ProductSaleApi.sln
│   │
│   └── ProductSaleApi/
│       ├── Controllers/
│       ├── Contracts/
│       ├── Domain/
│       │   ├── Entities/
│       │   └── Exceptions/
│       ├── Extensions/
│       ├── Mapping/
│       ├── Middleware/
│       ├── Migrations/
│       ├── Options/
│       ├── Persistence/
│       │   ├── Configurations/
│       │   └── Seed/
│       ├── Services/
│       ├── wwwroot/
│       │   └── Pictures/
│       ├── Program.cs
│       ├── appsettings.json
│       └── ProductSaleApi.csproj
│
├── docs/
│   ├── api.md
│   └── architecture.md
│
├── .gitignore
├── LICENSE
└── README.md
```

---

# Getting Started

## Prerequisites

Make sure the following are installed:

* .NET SDK 8.0+
* Node.js and npm
* Angular CLI
* SQL Server LocalDB or another SQL Server instance
* Git

---

## 1. Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/ProductSaleManager.git
cd ProductSaleManager
```

Replace `YOUR-USERNAME` with your GitHub username.

---

# Run the Backend API

Navigate to the API project:

```bash
cd server/ProductSaleApi
```

Restore dependencies:

```bash
dotnet restore
```

Run the API:

```bash
dotnet run
```

The API runs at:

```text
http://localhost:5113
```

Swagger UI:

```text
http://localhost:5113/swagger
```

---

## Database Setup

The application uses Entity Framework Core with SQL Server.

Default connection string:

```json
{
  "ConnectionStrings": {
    "Default": "Server=(localdb)\\MSSQLLocalDB;Database=ProductSaleDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

The connection string can be changed in:

```text
server/ProductSaleApi/appsettings.json
```

Pending EF Core migrations are automatically applied when the API starts.

The initial database contains:

* 6 sample products
* 14 sample sale records

---

# Run the Angular Frontend

Open another terminal and navigate to:

```bash
cd client
```

Install dependencies:

```bash
npm install
```

Start the Angular development server:

```bash
ng serve
```

You can also use:

```bash
npm start
```

Open:

```text
http://localhost:4200
```

The Angular development environment connects to:

```text
http://localhost:5113
```

The API URL is configured in:

```text
client/src/environments/environment.development.ts
```

---

# REST API

Base URL:

```text
http://localhost:5113/api/products
```

## API Endpoints

| Method   | Endpoint                       | Description                                 |
| -------- | ------------------------------ | ------------------------------------------- |
| `GET`    | `/api/products`                | Get all products                            |
| `GET`    | `/api/products?search={value}` | Search products by name                     |
| `GET`    | `/api/products?onSale=true`    | Filter products currently on sale           |
| `GET`    | `/api/products/stats`          | Get dashboard statistics                    |
| `GET`    | `/api/products/{id}`           | Get a product by ID                         |
| `POST`   | `/api/products`                | Create a product                            |
| `PUT`    | `/api/products/{id}`           | Update a product and reconcile sale records |
| `DELETE` | `/api/products/{id}`           | Delete a product                            |
| `POST`   | `/api/products/{id}/image`     | Upload or replace a product image           |
| `DELETE` | `/api/products/{id}/image`     | Remove a product image                      |

More API documentation is available in:

[`docs/api.md`](docs/api.md)

Ready-to-run API requests are also available in:

```text
server/ProductSaleApi/ProductSaleApi.http
```

---

## Example Product Request

```json
{
  "productName": "Gaming Laptop",
  "price": 95000,
  "size": 2,
  "onSale": true,
  "sales": [
    {
      "saleId": null,
      "date": "2026-08-14",
      "quantity": 5
    }
  ]
}
```

---

## API Error Format

The API uses a consistent error-response structure.

Example:

```json
{
  "status": 400,
  "title": "Validation failed",
  "message": "One or more fields are invalid.",
  "errors": {
    "ProductName": [
      "Product name must be 2-80 characters."
    ]
  },
  "traceId": "0HN7..."
}
```

The Angular HTTP interceptor converts API failures into a consistent application error model.

---

# Product Image Upload

Product images are stored in:

```text
server/ProductSaleApi/wwwroot/Pictures
```

Supported formats:

* JPEG
* JPG
* PNG
* WebP

Maximum upload size:

```text
2 MB
```

Uploaded files receive generated filenames instead of trusting the original client filename.

When an image is replaced or removed, the old file is also removed from local storage.

---

# Angular Architecture

The frontend uses standalone Angular components and lazy-loaded routes.

Main application areas:

```text
core/
├── interceptors
├── models
├── services
└── state

features/
├── dashboard
├── products
└── not-found

shared/
├── components
└── pipes
```

Application state is handled through a signal-backed `ProductStore`.

Components consume state through signals and call store commands instead of accessing `HttpClient` directly.

---

## ProductStore Responsibilities

The store manages:

* Product data
* Loading states
* Search
* Product filters
* Sorting
* Dashboard statistics
* Best-selling products
* Recent sales
* Product creation
* Product updates
* Product deletion
* Image operations

---

# Dashboard

The dashboard displays server-computed and client-derived information including:

* Total products
* Products currently on sale
* Total units sold
* Inventory value
* Average product price
* Top-selling product
* Top-selling product leaderboard
* Recent sale records

---

# Validation

## Product

Product names must:

```text
Contain between 2 and 80 characters
```

Price must be:

```text
Greater than 0
```

Available product sizes:

```text
1 = Small
2 = Medium
3 = Large
```

## Sales

Sale quantity must be at least:

```text
1
```

Both Angular Reactive Forms and the ASP.NET Core API validate incoming data.

---

# Theme System

The application includes:

* Dark theme
* Light theme
* Theme persistence through local storage
* CSS design tokens
* Theme initialization before the main interface renders

---

# Design Highlights

The visual design is inspired by a retail shelf.

Key design elements include:

* Custom shelf-style product cards
* Price-tag visual treatment
* Dark and light color themes
* Dedicated typography for numerical information
* Sales visualization
* Visible keyboard focus states
* Reduced-motion support for users who prefer fewer animations

No external UI component framework is required.

---

# Troubleshooting

### Angular cannot connect to the API

If you see:

```text
Cannot reach the API. Start the server and try again.
```

make sure the backend is running:

```bash
cd server/ProductSaleApi
dotnet run
```

---

### Database migration fails

Verify the SQL Server connection string in:

```text
server/ProductSaleApi/appsettings.json
```

You can recreate the database with:

```bash
dotnet ef database drop
dotnet run
```

---

### Product images are not loading

Check that the API is running and verify:

```text
server/ProductSaleApi/wwwroot/Pictures
```

Example image URL:

```text
http://localhost:5113/Pictures/macbook-air-m1.jpg
```

---

### Angular CLI command is not available

Install Angular CLI globally:

```bash
npm install -g @angular/cli
```

Then run:

```bash
ng serve
```

---

# Future Improvements

Possible future enhancements include:

* JWT authentication
* Role-based authorization
* User management
* Pagination
* Advanced reporting
* Unit and integration tests
* Docker support
* Docker Compose
* Deployment configuration
* Cloud image storage
* Audit logging

---

# Documentation

Additional project documentation:

* [`API Documentation`](docs/api.md)
* [`Architecture Documentation`](docs/architecture.md)


---

## Author

Developed as a full-stack Angular and ASP.NET Core project.
