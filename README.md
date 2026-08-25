# Legacy Store — eCommerce Application

Full-stack e-commerce application with a **Vue.js 3 SPA frontend** and a **WCF REST/JSON backend** on .NET Framework 4.7 (EF6 + SQL Server + ASP.NET Identity 2). The UI uses Bootstrap 3.4.1 with product catalog, cart, a 3-step checkout wizard, authentication and order history.

```
Assignment-vue_wcf/
├─ README.md
├─ .gitignore
├─ backend/
│   ├─ database/               # SQL setup scripts (DB, tables, seed data, Identity schema)
│   └─ EcommerceBackend/       # Visual Studio 2022 solution
│       ├─ Ecommerce.Core/     # domain models, view models, interfaces
│       ├─ Ecommerce.Data/     # EF6 database-first repositories (EDMX)
│       ├─ Ecommerce.Services/ # business services
│       └─ Ecommerce.Wcf/      # WCF REST services — the API host
└─ frontend/                   # Vue 3 + Vite SPA
    ├─ public/                 # product images, jQuery/Bootstrap/DataTables assets
    └─ src/
        ├─ components/         # navbar, sidebar, mini-cart, category tree
        ├─ views/              # home, products, detail, cart, auth, orders, checkout
        ├─ stores/             # Pinia: auth, cart, checkout, categories
        ├─ services/           # axios client (bearer token, 401 handling)
        ├─ router/             # routes + auth/checkout guards
        └─ utils/              # currency formatting
```

## Prerequisites

- Visual Studio 2022 (".NET Framework 4.7 targeting pack" + WCF tooling)
- SQL Server Express with the `LegacyEcommerceDb` database created.
  First-time setup (run in SSMS or `sqlcmd`, in order):
  1. Enable Mixed Mode auth (Server Properties → Security → SQL Server and
     Windows Authentication mode), then restart the `MSSQL$SQLEXPRESS` service.
  2. `backend/database/01_create_database.sql` (creates DB + `legacy_app_user` login)
  3. `backend/database/02_create_tables.sql` (business tables)
  4. `backend/database/03_seed_data.sql` (categories + 6 products)
  5. `backend/database/04_create_identity_tables.sql` (AspNet* user tables)

  Verify: `SELECT * FROM Product;` returns 6 rows.
- Node.js 18+ / npm

## Run the backend (Visual Studio)

1. Open `backend/EcommerceBackend/EcommerceBackend.sln`.
2. Restore NuGet packages (automatic on build).
3. Set **Ecommerce.Wcf** as the startup project and press **F5** —
   IIS Express hosts the API at `http://localhost:52001/`.
4. Sanity check: open `http://localhost:52001/Services/HealthService.svc/status` —
   it should return `{"status":"ok",...}`. The site root shows an API landing page
   listing all endpoints.

> Connection strings live in `backend/EcommerceBackend/Ecommerce.Wcf/Web.config`
> (`LegacyEcommerceDbEntities` and `DefaultConnection`). Adjust the server/user
> there if your SQL instance differs.

## Run the frontend (terminal)

```
cd frontend
npm install
npm run dev
```

Open `http://localhost:5175/`. The Vite dev server proxies `/api/*` to the
WCF host at `http://localhost:52001` (see `vite.config.js`), so no CORS setup
is needed during development.

## Features

- Product catalog with category sidebar (nested tree), price filters and sorting
- Product detail page with image gallery and variants
- Cart with quantity updates (persisted in the browser via Pinia + localStorage)
- 3-step checkout wizard: Address → Shipping (Standard $5 / Express $15) → Payment
- Card validation: number format, CVV, and a real expiry-date check
- Register / Login / Logout (ASP.NET Identity 2, bearer tokens)
- Purchases require login — enforced server-side and via router guards
- Order history with jQuery DataTables
- Health/status endpoint for quick diagnostics

## API surface (WCF REST, JSON)

| Service | Endpoint |
|---|---|
| Health | `GET /Services/HealthService.svc/status` |
| Category tree | `GET /Services/CategoryService.svc/tree` |
| Products | `GET /Services/ProductService.svc/products?categoryId=&minPrice=&maxPrice=&sortBy=` |
| Product detail | `GET /Services/ProductService.svc/products/{id}` |
| Login | `POST /Services/AuthService.svc/login` |
| Register | `POST /Services/AuthService.svc/register` |
| Current user | `GET /Services/AuthService.svc/me` (Bearer token) |
| Logout | `POST /Services/AuthService.svc/logout` |
| Place order | `POST /Services/CheckoutService.svc/complete` (Bearer token) |
| Order history | `GET /Services/OrderService.svc/orders` (Bearer token) |

Errors return a JSON body: `{"error":"message"}` with HTTP 400/401/404.

## Architecture notes

- **Auth**: ASP.NET Identity 2 with bearer tokens (25-min sliding expiration,
  kept in server memory). Protected endpoints return 401; the frontend
  auto-logs-out and redirects to Login with a return URL when a token expires.
- **Orders**: order email always comes from the authenticated account; the
  address form email is never trusted for ownership.
- **Cart & checkout**: cart and wizard state live client-side (Pinia +
  localStorage). At order placement the server re-loads product prices from
  the database and recomputes shipping cost — client-sent values are never
  trusted for pricing. Card data is validated and discarded, never stored.
- **UI**: Bootstrap 3.4.1 CSS + Site.css served locally; jQuery 3.4.1,
  Bootstrap JS and DataTables are loaded from `public/`.

## Production build

```
cd frontend
npm run build     # outputs frontend/dist/
```

Deploy `frontend/dist/` to IIS as a static site next to the WCF application.
Set `VITE_API_BASE` to the absolute WCF URL at build time; CORS is configured
server-side via `Cors:AllowedOrigins` in the WCF `Web.config`.
