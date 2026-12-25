# Step 3: Menus

Stories US-05 to US-08. Design: [quickbite-design.md](../specs/quickbite-design.md).

## Part A: backend

| Story | Endpoint | Tests |
|---|---|---|
| US-05 | `POST /api/restaurants/{id}/dishes` | 201 and available by default; every limit; unknown restaurant is 404 |
| US-06 | `PUT /api/restaurants/{id}/dishes/{dishId}` | same limits as US-05; keeps availability; another restaurant's dish is 404 |
| US-07 | `PUT /api/restaurants/{id}/dishes/{dishId}/availability` | switches both ways; missing value is 400; unknown dish is 404 |
| US-08 | `GET /api/restaurants/{id}/dishes` | category, maximum price and available filters, alone and together; both sorts in both directions; pages and totals; unknown restaurant is 404 |

Also in this part: the `Dishes` table, sample menus, the real available dish count in US-03, and requests in `backend/QuickBite.http`.

US-06 AC2 (an edit never changes a placed order) and US-07 AC3 (an unavailable dish cannot be ordered) are tested in step 5, when orders exist.

## Part B: frontend

The menu on the restaurant page with its filters, and a menu editor for the restaurant manager. Starts after Part A has been reviewed.
