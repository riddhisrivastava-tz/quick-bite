# QuickBite

A food ordering platform: customers order from local restaurants, and restaurants fulfil the orders. It has a .NET 10 API and an Angular 21 frontend.

**Status:** US-01 to US-14 (Sprint 1) are done, in the API and on screen: restaurants, menus, customer sign-up, placing and viewing an order, order history, and moving an order forward or cancelling it. Features are added one at a time.

## What you need

- .NET 10 SDK
- Docker Desktop, running
- Node.js 24 (only for the frontend)

## Run the API

From the repository root:

```bash
docker compose up -d --wait
dotnet run --project backend/src/QuickBite.Api
```

Open http://localhost:5080/scalar for the API docs. PostgreSQL runs on port **5433**, so it does not clash with one already on your machine.

| I want to | Command |
|---|---|
| Stop the API | `Ctrl+C` |
| Stop the database, keep its data | `docker compose down` |
| Start again with an empty database | `docker compose down -v`, then the two commands above |

## Run the frontend

Keep the API running. In a second terminal, from the `frontend` folder:

```bash
npm install
npm start
```

Open http://localhost:4200. Requests to `/api` are passed on to the API at port 5080.

## Run the tests

From the `backend` folder:

```bash
dotnet test
```

From the `frontend` folder:

```bash
npm test -- --watch=false
```

The backend integration tests start their own temporary PostgreSQL container, so Docker must be running. They never touch your development database.

## Settings

| Setting | Default | Meaning |
|---|---|---|
| `Delivery:Fee` | 40 | Delivery fee in rupees |
| `Delivery:FreeFrom` | 500 | Delivery is free when the dishes cost this much or more |

They are in `backend/src/QuickBite.Api/appsettings.json`. Restart the API after changing them. Orders already placed keep the fee they were charged.

## Design

| Project | Job |
|---|---|
| `QuickBite.Domain` | Business rules. Depends on nothing. |
| `QuickBite.Application` | Use cases, and the interfaces they need. |
| `QuickBite.Infrastructure` | EF Core and PostgreSQL. |
| `QuickBite.Api` | HTTP: controllers, validation, error responses. |

The business rules sit in the centre and know nothing about the database or the web, so they can be tested on their own. A unit test fails if an inner project starts depending on an outer one.

**Error responses** all use `ProblemDetails`:

| Status | Meaning |
|---|---|
| 400 | The request itself is wrong, which can be told from the request alone |
| 404 | The restaurant, customer or order does not exist |
| 409 | The request clashes with the current state |
| 422 | The request is well formed, but a business rule blocks it |

More detail: [design](docs/specs/quickbite-design.md) and [assignment](docs/assignment.md).
