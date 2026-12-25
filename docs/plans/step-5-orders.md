# Step 5: Place and view an order

Stories US-10 and US-11. Design: [quickbite-design.md](../specs/quickbite-design.md), sections 6, 12.4 and 12.5.

## Part A: backend

| Story | Endpoint | Tests |
|---|---|---|
| US-10 | `POST /api/orders` | full order returned; the three delivery fee examples; fee read from configuration; every 400, 404 and 422 case; a refused order saves nothing |
| US-11 | `GET /api/orders/{id}` | same order as when it was placed; unknown order is 404; one database query however many dishes |

Now that orders exist, this step also tests that editing a dish (US-06), taking it off sale (US-07) or closing the restaurant (US-04) leaves placed orders unchanged.

## Part B: frontend

| Story | Page | Tests |
|---|---|---|
| US-10 | Add buttons on the menu, `/basket` | limits of 10 per dish and 20 dishes; one restaurant at a time, asking before replacing; survives a refresh; a double click orders once; a refused order keeps the basket |
| US-11 | `/orders/:id` | checked by hand, including an unknown order |
