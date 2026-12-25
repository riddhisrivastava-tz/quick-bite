# Step 4: Customers

Story US-09. Design: [quickbite-design.md](../specs/quickbite-design.md).

## Part A: backend

| Story | Endpoint | Tests |
|---|---|---|
| US-09 | `POST /api/customers` | 201 with the join time; every field's limits; a repeated email in another mix of cases is 409; two sign-ups at the same moment give one 201 |

Also in this part: the `Customers` table with a unique index on email, three sample customers, and requests in `backend/QuickBite.http`.

## Part B: frontend

| Story | Page | Tests |
|---|---|---|
| US-09 | `/sign-up` | signs up; a repeated email is explained; invalid details are not sent; the customer is still known after a refresh |

There is no login, so the browser remembers the customer. It stores only the number and name.

Entering an existing customer number was added in step 6, because it is checked with the order history endpoint (US-12).
