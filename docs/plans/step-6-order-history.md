# Step 6: Order history

Story US-12. Design: [quickbite-design.md](../specs/quickbite-design.md).

| Part | Where | Tests |
|---|---|---|
| Backend | `GET /api/customers/{id}/orders` | newest first; pages and totals; status filter; counts different dishes; only this customer's orders; no orders is an empty list; unknown customer is 404 |
| Order history page | `/orders` | status and page in the URL reach the API; changing the status goes back to page 1; nobody remembered |
| Existing customer number | `/sign-up` | finds the name in the latest order; unknown customer; text that is not a number |

No endpoint fetches a customer, because no story asks for one. So the existing customer form checks the number with the order history, and takes the name from the latest order. Somebody without orders is shown as "Customer 3".
