# Step 7: Move an order forward, or cancel it

Stories US-13 and US-14, and Figures 3 and 4. Design: [quickbite-design.md](../specs/quickbite-design.md).

| Part | Where | Tests |
|---|---|---|
| Rules | `Order.MoveTo` and `Order.Cancel` | every pair of statuses; cancelling from every status; the messages; the time is recorded |
| Move forward | `PUT /api/orders/{id}/status` | the whole journey in Figure 4; skipping, going back and repeating are 409; unknown or missing status is 400; `Cancelled` is 400 and names the cancel endpoint; unknown order is 404 |
| Cancel | `POST /api/orders/{id}/cancel` | works while Placed; 409 with the reason after that; unknown order is 404 |
| Two changes at once | `xmin` version on `Orders` | both read before either saves; eight requests together, exactly one succeeds |
| Customer's order page | `/orders/:id` | asks before cancelling; a refused cancellation says why and shows the new status |
| Restaurant's order page | `/manage/orders/:id`, opened by number from `/manage` | one button for the next step; none when finished; the customer cancelled first |

`xmin` is a column PostgreSQL already keeps on every row. The migration mentions it, but only `StatusChangedAt` is really added.

There is no list of a restaurant's orders, because no story asks for one.
