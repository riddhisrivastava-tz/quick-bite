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

| Story | Page | Tests |
|---|---|---|
| US-05, US-06 | `/manage/restaurants/:id` | adds and edits; price limits; a failed save keeps the form open |
| US-07 | `/manage/restaurants/:id` | the switch takes a dish off sale |
| US-08 | `/restaurants/:id` | filters in the URL reach the API; nonsense is ignored; unavailable dishes are marked; clearing filters |
