# QuickBite design

Status: approved

## 1. Intent

QuickBite is a training capstone: a food ordering backend for platform admins, restaurant managers and customers. The graded deliverable is the .NET API, its tests, README and `.http` file. An Angular frontend is also wanted, although the assignment lists any UI as out of scope.

The assignment (US-01 to US-16, see [assignment.md](../assignment.md)) is the source of truth. If this document and a story disagree, the story wins.

**Goals**
- Every acceptance criterion met and covered by a test.
- Works from a fresh clone, with Docker for PostgreSQL, migrations and sample data.
- Built feature by feature, in steps small enough to review and explain.

**Non-goals:** login, payment, delivery tracking, notifications, ratings, microservices, messaging, and endpoints the stories do not need.

**Anti-goals**
- A frontend that delays or breaks the graded backend.
- Architecture the author cannot explain.
- Recreating the database in Sprint 2.

## 2. Approaches considered

| Approach | Trade-off |
|---|---|
| Whole backend, then whole frontend | Graded work is safe earliest, but no screens for a long time |
| **Backend base, then each feature with its backend and UI (chosen)** | Each feature is finished end to end; Sprint 2 revisits some screens |
| Frontend for all roles with extra endpoints | Nicer demo, but goes beyond the assignment |

Chosen by the project owner. The frontend covers only the listed features and uses only the endpoints in section 5. Within each step the backend is finished and tested before its UI starts.

## 3. Structure

```
backend/
  QuickBite.slnx
  src/QuickBite.Domain            entities and rules; references nothing
  src/QuickBite.Application       use cases, repository/query interfaces, DTOs; references Domain
  src/QuickBite.Infrastructure    EF Core, migrations, queries, seeding; references Application
  src/QuickBite.Api               controllers, request validation, error handling, wiring
  tests/QuickBite.UnitTests
  tests/QuickBite.IntegrationTests
  QuickBite.http
frontend/                         Angular 21 + Tailwind CSS
docker-compose.yml                PostgreSQL 17 on host port 5433 (5432 is often taken)
README.md
```

- .NET 10, ASP.NET Core controllers, EF Core 10 with Npgsql, OpenAPI with Scalar.
- Writes: controller -> use case handler -> aggregate -> repository -> unit of work.
- Reads: Application declares query interfaces; Infrastructure implements them with `AsNoTracking` projections straight to DTOs.
- No MediatR, AutoMapper, generic repository or domain events. Nothing in scope needs them.
- Time comes from `TimeProvider`; all times are UTC, stored as `timestamptz`.

## 4. Data model

IDs are database-generated integers, so an order number is easy to read and type. All money is `numeric(10,2)`, INR.

| Aggregate | Fields |
|---|---|
| **Restaurant** | Id, Name (100), City (100), IsOpen, JoinedAt |
| **Dish** | Id, RestaurantId, Name (100), Description (500, nullable), Price, Category, IsAvailable; Sprint 2: IsVegetarian |
| **Customer** | Id, FullName (100), Email (254), Phone (10), JoinedAt |
| **Order** | Id, CustomerId, RestaurantId, Status, Subtotal, DeliveryFee, Total, PlacedAt, StatusChangedAt (nullable); Sprint 2: CancellationReason (250, nullable), CancelledAt (nullable) |
| **OrderLine** (inside Order) | Id, OrderId, DishId, DishName, UnitPrice, Quantity, LineTotal |

- Dish is its own aggregate because a menu can grow large.
- OrderLine stores a copy of the dish name and price, so later edits never change an order.
- Foreign keys from orders to customers, restaurants and dishes use `Restrict`. There are no delete endpoints. Only Order -> OrderLine cascades.
- Email is trimmed and lower-cased before saving, with a unique index as the final guard.
- Order has a concurrency token (PostgreSQL `xmin`), so a cancel and a "start preparing" at the same moment cannot both succeed; the loser gets 409.
- Enums are stored as text and sent as text in JSON. Category is `Starter`, `MainCourse`, `Dessert` or `Beverage`. Status is `Placed`, `Preparing`, `OutForDelivery`, `Delivered` or `Cancelled`.
- Limits: dish price above 0 and at most 10,000; phone exactly 10 digits, no prefix rule.
- A new restaurant starts closed and a new dish starts available. Callers cannot set these, or any date, when creating.

## 5. API

| Story | Endpoint | Success |
|---|---|---|
| US-01 | `POST /api/restaurants` | 201 + Location |
| US-02 | `GET /api/restaurants?city&isOpen&sortBy=name\|joinedAt&sortDirection=asc\|desc&page&pageSize` | 200 |
| US-03 | `GET /api/restaurants/{id}` | 200 |
| US-04 | `PUT /api/restaurants/{id}/open-status` `{ isOpen }` | 204 |
| US-05 | `POST /api/restaurants/{id}/dishes` | 201 |
| US-06 | `PUT /api/restaurants/{id}/dishes/{dishId}` | 204 |
| US-07 | `PUT /api/restaurants/{id}/dishes/{dishId}/availability` `{ isAvailable }` | 204 |
| US-08 | `GET /api/restaurants/{id}/dishes?category&maxPrice&availableOnly&sortBy=name\|price&sortDirection&page&pageSize` | 200 |
| US-09 | `POST /api/customers` | 201 |
| US-10 | `POST /api/orders` `{ customerId, restaurantId, items: [{ dishId, quantity }] }` | 201 + Location |
| US-10 | `GET /api/delivery-fee` (for the basket) | 200 `{ fee, freeFrom }` |
| US-11 | `GET /api/orders/{id}` | 200 |
| US-12 | `GET /api/customers/{id}/orders?status&page&pageSize` | 200 |
| US-13 | `PUT /api/orders/{id}/status` `{ status }` | 200 `{ id, status, statusChangedAt }` |
| US-14 | `POST /api/orders/{id}/cancel` `{ reason }` | 200 `{ id, status, statusChangedAt }` |
| US-15 | adds `isVegetarian` to dish requests and responses, `vegetarianOnly` to the menu | |
| US-16 | makes `reason` required when cancelling; adds `cancellationReason` and `cancelledAt` to US-11 | |

Every 201 returns the created item in the body. For US-10 that is the full order in the same shape as US-11: number, status, dish lines, subtotal, delivery fee and total.

US-05 and US-09 return the created item without a Location header, because no story asks for an endpoint to fetch one dish or one customer.

**Lists** return `{ items, page, pageSize, totalCount, totalPages }`. Page starts at 1; page size defaults to 10, maximum 50; values outside that are 400. A page past the end is an empty list. Every sort ends with Id so pages are stable. Default sort is name ascending. The city filter ignores case.

## 6. Rules

**Errors.** Every error is `ProblemDetails`.

| Status | Source |
|---|---|
| 400 | Request validation in the API layer, before any lookup |
| 404, 409, 422 | Domain/application exceptions, mapped by one `IExceptionHandler` |
| 500 | Anything else, logged in full, with a generic message to the caller |

The domain also guards its own invariants. An invalid value reaching the domain means API validation was missed, so it is a bug and gives 500.

**Placing an order**, in this order:
1. 400: no items, over 20, quantity outside 1-10, or the same dish twice.
2. 404: customer or restaurant does not exist.
3. 422: restaurant is closed.
4. 422: any dish is from another restaurant, unavailable, or does not exist. The response lists every problem dish with its ID, name (if known) and reason.
5. Copy names and prices, work out line totals, subtotal, fee and total, then save as Placed.

**Delivery fee.** `Delivery:Fee` (40) and `Delivery:FreeFrom` (500) in configuration, checked at startup. Fee applies when subtotal < FreeFrom.

**Status.** Placed -> Preparing -> OutForDelivery -> Delivered; Placed -> Cancelled. The rules live in `Order.MoveTo` and `Order.Cancel`. Skipping, going back, repeating the current status, or changing a final order is 409. Sending `Cancelled` to the status endpoint is 400 and points to the cancel endpoint. Every change, including cancelling, sets StatusChangedAt.

**Queries.** Order details load in one projection with no query per dish. "Number of dishes" in the history is the number of different dishes, not the total quantity. Restaurant details count available dishes in the database.

**Prices** with more than 2 decimal places are 400. Text fields are trimmed, and blank counts as missing.

**Logging.** `ILogger<T>` templates for order placed, status changed (including cancelled) and unexpected errors. No customer email or phone in logs.

## 7. Sprint 2

Sprint 1 is tagged `v1.0-sprint1` and treated as live. Its migrations are never edited afterwards.

- US-15: new non-null `IsVegetarian` column, default false. In requests it is optional: leaving it out means false when adding a dish, and keeps the current value when editing, so an older client changing a price cannot remove the label.
- US-16: two new nullable columns. The reason is required for new cancellations (1-250 characters, not blank); older cancelled orders keep null values.
- An integration test migrates a database to the last Sprint 1 migration, inserts data, upgrades it, and checks nothing was lost.

## 8. Sample data

In Development, startup applies migrations and then adds sample restaurants if there are none, sample menus if there are no dishes, and sample customers if there are none: about 6 restaurants in 3 cities (one closed), 6-8 dishes each (some unavailable), and 3 customers. Data already present is never touched.

## 9. Frontend

Angular 21 with standalone components and signals, Tailwind CSS 4, and a development proxy from `/api` to the API, so no CORS setup is needed. No login: one navigation bar links to three areas.

| Area | Screens | Stories |
|---|---|---|
| Customer | Restaurant list, restaurant with menu and basket, sign up, order details with cancel, order history | 02, 03, 08-12, 14-16 |
| Restaurant | Choose restaurant, open/close, add/edit dishes, availability; open an order by number and move it forward | 04-07, 13, 15 |
| Admin | Add a restaurant | 01 |

- After sign-up the browser remembers the customer in local storage. Ordering without one leads to sign-up.
- The sign-up screen also accepts an existing customer number, for sample customers or a new browser. It is checked with the order history endpoint (404 means no such customer), so no extra endpoint is needed. The number is shown after sign-up.
- The basket lives in the browser and holds one restaurant's dishes at a time.
- The basket shows the subtotal, delivery fee and total before ordering. It reads the two configured values from `GET /api/delivery-fee`, the one endpoint no story lists, so they are never hard-coded in the UI. The API still works out the charge when the order is placed. If the values cannot be loaded, the basket shows the subtotal only and ordering still works.
- API error messages are shown to the user. Lists have loading, empty and error states.
- Visual style: [ui-design.md](ui-design.md).

## 10. Testing

- **Unit (xUnit):** domain rules, fee boundaries (320, 499.99, 500), every status transition, use cases with faked boundaries, request validation, and an architecture test for project references.
- **Integration (xUnit, `WebApplicationFactory`, Testcontainers PostgreSQL):** each endpoint's success and failure statuses, duplicate email in mixed case, order unchanged after a dish edit, and the Sprint 2 upgrade. Docker must be running.
- **Frontend:** Angular's default test runner for the basket and key form logic.

## 11. Build order

Each step ends with passing tests, an updated `.http` file, a commit and a pause for review.

1. Backend base: solution, Docker PostgreSQL, error handling, paging, test projects
2. Restaurants: US-01 to US-04, then Angular setup and their screens
3. Menus: US-05 to US-08 (the available dish count in US-03 is real from here)
4. Customers: US-09
5. Place and view an order: US-10, US-11
6. Order history: US-12
7. Move forward and cancel: US-13, US-14
8. Sprint 1 wrap-up: sample data review, README, fresh-clone check, tag
9. Vegetarian dishes: US-15
10. Cancellation reason: US-16
11. Final README and fresh-clone check

If time runs short, frontend screens are dropped before any backend work.

## 12. Flows and diagrams

### 12.1 How the parts fit together

Solid arrows are calls at run time.

```mermaid
flowchart LR
    Browser["Angular app"] -->|"HTTP /api"| Api["Api: controllers, validation, error handler"]
    Http["QuickBite.http"] -->|HTTP| Api
    Api --> App["Application: use cases"]
    App --> Dom["Domain: entities and rules"]
    App -->|"through interfaces"| Infra["Infrastructure: EF Core"]
    Infra --> Db[("PostgreSQL")]
```

### 12.2 Project references

Dependencies point towards the business rules. Domain references nothing.

```mermaid
flowchart BT
    App["Application"] --> Dom["Domain"]
    Infra["Infrastructure"] --> App
    Api["Api"] --> App
    Api -->|"wiring in Program.cs only"| Infra
```

### 12.3 Data model

```mermaid
erDiagram
    RESTAURANT ||--o{ DISH : "has on its menu"
    RESTAURANT ||--o{ ORDER : receives
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_LINE : contains
    DISH ||--o{ ORDER_LINE : "is copied into"
    RESTAURANT {
        int Id PK
        string Name
        string City
        bool IsOpen
        datetime JoinedAt
    }
    DISH {
        int Id PK
        int RestaurantId FK
        string Name
        string Description "nullable"
        decimal Price
        string Category
        bool IsAvailable
        bool IsVegetarian "Sprint 2"
    }
    CUSTOMER {
        int Id PK
        string FullName
        string Email UK
        string Phone
        datetime JoinedAt
    }
    ORDER {
        int Id PK
        int CustomerId FK
        int RestaurantId FK
        string Status
        decimal Subtotal
        decimal DeliveryFee
        decimal Total
        datetime PlacedAt
        datetime StatusChangedAt "nullable"
        string CancellationReason "Sprint 2, nullable"
        datetime CancelledAt "Sprint 2, nullable"
    }
    ORDER_LINE {
        int Id PK
        int OrderId FK
        int DishId FK
        string DishName "copy"
        decimal UnitPrice "copy"
        int Quantity
        decimal LineTotal
    }
```

### 12.4 Placing an order: checks and pricing

```mermaid
flowchart TD
    Start(["POST /api/orders"]) --> Valid{"Request valid? 1-20 dishes, quantity 1-10, no repeats"}
    Valid -->|No| E400["400 Bad request"]
    Valid -->|Yes| Exists{"Customer and restaurant exist?"}
    Exists -->|No| E404["404 Not found"]
    Exists -->|Yes| Open{"Restaurant open?"}
    Open -->|No| Closed["422 Restaurant is closed"]
    Open -->|Yes| Dishes{"All dishes from this restaurant and available?"}
    Dishes -->|No| Bad["422 Lists every problem dish"]
    Dishes -->|Yes| Copy["Copy dish names and prices, work out line totals and subtotal"]
    Copy --> Fee{"Subtotal below 500?"}
    Fee -->|Yes| Paid["Delivery fee 40"]
    Fee -->|No| Free["Delivery fee 0"]
    Paid --> Save["Total = subtotal + fee, save as Placed"]
    Free --> Save
    Save --> Done(["201 Created"])
```

The values 40 and 500 are the configurable defaults. A rejected order is never saved.

This covers Figure 1 of the assignment. The one difference is that the request check (400) runs first here, because it needs no database lookup. The assignment says its order of checks is illustrative.

### 12.5 Placing an order: through the layers

```mermaid
sequenceDiagram
    actor Customer
    participant UI as Angular app
    participant Api as OrdersController
    participant Handler as PlaceOrder handler
    participant Order as Order (Domain)
    participant Db as PostgreSQL

    Customer->>UI: Place order
    UI->>Api: POST /api/orders
    Api->>Api: Validate the request
    Api->>Handler: Place this order
    Handler->>Db: Load customer, restaurant and dishes
    Db-->>Handler: Current data
    Handler->>Order: Create with dishes and fee rule
    Order->>Order: Check rules, copy prices, work out totals
    Order-->>Handler: Order with status Placed
    Handler->>Db: Save order and lines together
    Db-->>Handler: Order number
    Handler-->>Api: Created order
    Api-->>UI: 201 Created with number, lines and totals
    UI-->>Customer: Show order details
```

This is Figure 2 of the assignment with the API split into its layers. If any check fails, the API stops and returns 400, 404 or 422, and nothing is saved.

### 12.6 Order lifecycle

```mermaid
stateDiagram-v2
    [*] --> Placed: customer places order
    Placed --> Preparing: restaurant
    Preparing --> OutForDelivery: restaurant
    OutForDelivery --> Delivered: restaurant
    Placed --> Cancelled: customer
    Delivered --> [*]
    Cancelled --> [*]
```

Any other change is a 409.

### 12.7 An order's journey, with a late cancellation refused

```mermaid
sequenceDiagram
    actor Customer
    actor Restaurant
    participant Api as QuickBite API

    Customer->>Api: Place order
    Api-->>Customer: 201, Placed
    Restaurant->>Api: Move to Preparing
    Api-->>Restaurant: 200, now Preparing
    Customer->>Api: Cancel order
    Api-->>Customer: 409, already being prepared
    Restaurant->>Api: Move to OutForDelivery
    Api-->>Restaurant: 200, now OutForDelivery
    Restaurant->>Api: Move to Delivered
    Api-->>Restaurant: 200, now Delivered (final)
    Customer->>Api: View order
    Api-->>Customer: 200, full details, Delivered
```

Had the customer cancelled before the move to Preparing, the order would have become Cancelled. One integration test runs this whole journey.

### 12.8 How errors become responses

```mermaid
flowchart LR
    Req(["Request"]) --> Check{"Passes validation?"}
    Check -->|No| B400["400"]
    Check -->|Yes| Run["Use case and domain rules"]
    Run -->|Success| Ok["200, 201 or 204"]
    Run -->|Exception| Handler["Global exception handler"]
    Handler -->|"Not found"| N404["404"]
    Handler -->|Conflict| C409["409"]
    Handler -->|"Business rule"| U422["422"]
    Handler -->|"Anything else, logged"| S500["500"]
```

### 12.9 Screen map

```mermaid
flowchart TD
    Nav["Navigation bar"] --> List["Restaurant list"]
    Nav --> Signup["Sign up"]
    Nav --> History["My orders"]
    Nav --> Choose["Restaurant area: choose restaurant"]
    Nav --> Admin["Admin: add a restaurant"]
    List --> Menu["Restaurant, menu and basket"]
    Menu -->|"Place order"| Details["Order details, cancel"]
    Menu -->|"Not signed up"| Signup
    History --> Details
    Choose --> Manage["Open or close, dishes, availability"]
    Nav --> Find["Restaurant area: open order by number"]
    Find --> Move["Move order forward"]
```

## 13. Left to the builder

Class and file names, exact wording of messages, sample data content, and package patch versions.
