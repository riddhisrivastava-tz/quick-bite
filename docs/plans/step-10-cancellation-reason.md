# Step 10: Reason for cancellation

Story US-16, the second change after release. Design: [quickbite-design.md](../specs/quickbite-design.md), section 7.

| Part | Where | Tests |
|---|---|---|
| Upgrade | migration `AddOrderCancellation`: `CancellationReason` and `CancelledAt`, both nullable | the Sprint 1 database is upgraded with no row changed, and its cancelled order still opens with no reason or time |
| Cancelling | `POST /api/orders/{id}/cancel` with `{ reason }` | stored with the time; no body, missing, blank and over 250 characters are all 400, and the order stays Placed |
| Order details | `cancellationReason` and `cancelledAt` | shown for cancelled orders, null for the rest |
| Screens | the cancel form, and the reason on the customer's and restaurant's order pages | no reason and too long are explained; the reason reaches the API; an older cancelled order says none was recorded |

Before this change the request had no body. That is now a 400 naming `Reason`, not the 415 that ASP.NET Core would send by itself.

The reason is not written to the log, because customers can put personal details in it.
