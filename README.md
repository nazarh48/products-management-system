# Products Management System

A production-style coding assessment project with a .NET 8 ASP.NET Core Web API, Angular 22 dashboard, SQL Server LocalDB, EF Core migrations, JWT authentication, seed data, tests, and event-driven architecture documentation.

## Features

- JWT login with seeded administrator account.
- Protected product CRUD endpoints with search, colour/category/status filtering, sorting, paging, validation, and duplicate SKU conflicts.
- Dashboard summary calculated from SQL Server data: inventory value, colour/category charts, recent products, and low-stock products.
- Angular standalone app with responsive sidebar, header, profile dropdown, light/dark themes, loading states, validation errors, delete confirmation, and toast notifications.
- EF Core Code First migration named `InitialCreate`.
- Unit and integration test projects covering validation, auth, protected endpoints, colour filtering, duplicate SKU handling, and product workflows.

## Technology Stack

- Backend: .NET 8, ASP.NET Core Web API, EF Core 8, SQL Server LocalDB, JWT Bearer auth, FluentValidation, Serilog, Swagger/OpenAPI.
- Frontend: Angular 22, standalone components, Angular Router, Reactive Forms, HttpClient interceptors, SCSS, CSS custom properties, Chart.js with ng2-charts.
- Tests: xUnit, FluentAssertions, NSubstitute, WebApplicationFactory.

## Repository Structure

```text
backend/
  src/Products.Api
  src/Products.Application
  src/Products.Domain
  src/Products.Infrastructure
  tests/Products.UnitTests
  tests/Products.IntegrationTests
  Products.sln
frontend/products-web
docs/architecture.md
```

## Prerequisites

- .NET SDK capable of building `net8.0` projects.
- SQL Server LocalDB available at `(localdb)\MSSQLLocalDB`.
- Node.js and npm. This project was generated with Node `v24.16.0`, npm `11.13.0`, and Angular `22.0.6`.

## Database

Development connection string:

```text
Server=(localdb)\MSSQLLocalDB;Database=ProductsManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

It is stored under `ConnectionStrings:DefaultConnection` in `backend/src/Products.Api/appsettings.json`.

Migration and database update:

```bash
dotnet ef database update \
  --project backend/src/Products.Infrastructure \
  --startup-project backend/src/Products.Api
```

The API also applies pending migrations and runs idempotent seed data on startup. Seed data includes:

- Administrator: `admin@products.local`
- 22 realistic products across Electronics, Office, Home, Accessories, Fitness, and Gaming.

## Run

Backend:

```bash
dotnet restore backend/Products.sln
dotnet build backend/Products.sln
dotnet run --project backend/src/Products.Api --launch-profile http
```

Frontend:

```bash
cd frontend/products-web
npm install
npm start
```

Production frontend build:

```bash
cd frontend/products-web
npm run build
```

## URLs

- Angular: `http://localhost:4200`
- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- Health: `http://localhost:5000/health`

## Login

```text
Email: admin@products.local
Password: Admin123!
```

## API Endpoints

| Method | Route | Auth | Purpose |
| --- | --- | --- | --- |
| GET | `/health` | Anonymous | Safe health check |
| POST | `/api/auth/login` | Anonymous | JWT login |
| GET | `/api/products` | JWT | Paged product list with filters |
| GET | `/api/products/{id}` | JWT | Product details |
| POST | `/api/products` | JWT | Create product |
| PUT | `/api/products/{id}` | JWT | Update product |
| DELETE | `/api/products/{id}` | JWT | Delete product |
| GET | `/api/dashboard/summary` | JWT | Dashboard metrics |

Swagger supports login, JWT bearer authorization, and protected endpoint calls.

## Theme Behaviour

The Angular app detects the system theme on first visit, persists manual light/dark selection in `localStorage`, applies theme tokens before Angular bootstraps to avoid flashing, and styles cards, tables, inputs, charts, dropdowns, dialogs, and scrollbars for both modes.

## Testing

Build test projects:

```bash
dotnet build backend/Products.sln
```

Run tests when desired:

```bash
dotnet test backend/Products.sln
```

The suite currently includes 10 unit tests and 5 integration tests.

## Architecture

See [docs/architecture.md](docs/architecture.md) for the event-driven microservices architecture, including API Gateway, Identity, Products, Orders, Payments, Notifications, separate databases, message broker, eventual consistency, retry policies, dead-letter queues, idempotent consumers, correlation IDs, distributed tracing, and centralized logging.

```mermaid
flowchart LR
    Client[Angular Frontend]
    Gateway[API Gateway]
    Identity[Identity Service]
    Products[Products Service]
    Orders[Orders Service]
    Payments[Payments Service]
    Notifications[Notification Service]
    Broker[(Message Broker)]
    ProductDb[(Products Database)]
    OrdersDb[(Orders Database)]
    PaymentsDb[(Payments Database)]

    Client -->|HTTPS| Gateway
    Gateway --> Identity
    Gateway --> Products
    Gateway --> Orders
    Gateway --> Payments
    Products --> ProductDb
    Orders --> OrdersDb
    Payments --> PaymentsDb
    Products -->|ProductCreated| Broker
    Products -->|ProductStockChanged| Broker
    Orders -->|OrderCreated| Broker
    Payments -->|PaymentCompleted or PaymentFailed| Broker
    Broker --> Orders
    Broker --> Payments
    Broker --> Notifications
```

## Security Notes

The committed JWT secret is development-only and stored in `appsettings.Development.json`. Production should use managed secrets, short-lived access tokens, refresh-token rotation, HTTPS-only cookies or hardened token storage, stricter CORS, rate limiting, real identity management, and auditing.

For this assessment, the Angular app stores auth state in browser storage. That is convenient for local development but should be revisited for production threat models.

## Assumptions

- SQL Server LocalDB is the application database provider.
- The dashboard design follows the supplied textual visual requirements; no image file was present in the attachment directory.
- Angular uses the version supported by the installed Node/npm environment.

## Future Improvements

- Add refresh tokens and MFA through a dedicated identity service.
- Add OpenTelemetry tracing and structured request correlation IDs.
- Add optimistic concurrency on product updates.
- Add richer product image support and import/export workflows.
- Add CI pipelines for build, lint, tests, and deployment.

## Git

Local repository initialization:

```bash
git init
git add .
git commit -m "feat: complete products management system"
```

GitHub CLI was not installed on this machine. To publish manually:

```bash
git remote add origin https://github.com/<your-user>/products-management-system.git
git branch -M main
git push -u origin main
```
