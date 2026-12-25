# Step 2: Restaurants

Stories US-01 to US-04. Design: [quickbite-design.md](../specs/quickbite-design.md).

## Part A: backend

| Story | Endpoint | Tests |
|---|---|---|
| US-01 | `POST /api/restaurants` | 201 with Location that works; starts closed; join time recorded; blank or over 100 characters is 400 |
| US-02 | `GET /api/restaurants` | city (any case) and open filters, alone and together; both sorts in both directions; unsupported sort is 400; pages and totals |
| US-03 | `GET /api/restaurants/{id}` | details; unknown id is 404 |
| US-04 | `PUT /api/restaurants/{id}/open-status` | opens and closes; closed restaurant still listed; missing value is 400; unknown id is 404 |

Also in this part: the first migration, sample restaurants, and `backend/QuickBite.http`.

The available dish count is 0 until dishes exist in step 3.

## Part B: frontend

Angular 21 and Tailwind setup, with the look described in [ui-design.md](../specs/ui-design.md).

| Story | Page | Tests |
|---|---|---|
| US-01 | `/admin/restaurants/new` | adds and confirms; blank or over-long values are not sent |
| US-02 | `/restaurants` | filters in the URL reach the API; changing a filter goes back to page 1; nonsense in the URL is ignored; a failed load can be retried |
| US-03 | `/restaurants/:id` | checked by hand, including an unknown restaurant |
| US-04 | `/manage` | the switch opens a restaurant; a failed save keeps the old status |
