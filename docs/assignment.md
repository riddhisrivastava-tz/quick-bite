# QuickBite assignment: stories and rules

The requirements from the capstone assignment, reformatted for reference. If a table and a story disagree, the story wins.

## Business rules that apply everywhere

- **An order is a financial record.** What a customer was charged never changes after the order is placed, even if prices or dish names change.
- **Order history is permanent.** Removing a restaurant or customer must never erase past orders.
- **Money** is in INR, accurate to 2 decimal places.
- **Paging.** Every list is returned one page at a time.
- **Out of scope:** login and authentication, online payment, delivery-partner tracking, notifications, ratings and reviews, any user interface.

## Sprint 1, Part A: restaurants and menus

**US-01 Onboard a restaurant** (platform admin)
- AC1: Created with a name and a city. Both required; name at most 100 characters.
- AC2: Starts closed; the date and time it joined are recorded.
- AC3: The response returns the created restaurant, including its identifier and where it can be fetched.

**US-02 Browse restaurants** (customer)
- AC1: List restaurants, optionally only those in a given city and/or only those currently open.
- AC2: Sort by name or date joined, ascending or descending. Anything else is rejected.
- AC3: One page at a time, with the total number of matching restaurants and pages.

**US-03 View a restaurant** (customer)
- AC1: Shows name, city, whether it is open, and how many dishes are currently available.
- AC2: A restaurant that does not exist returns not found.

**US-04 Open or close a restaurant** (restaurant manager)
- AC1: Can be marked open or closed.
- AC2: While closed it still appears in browsing results, but takes no new orders.
- AC3: Orders already placed are unaffected by closing.

**US-05 Add a dish to the menu** (restaurant manager)
- AC1: Name (required, at most 100), optional description (at most 500), price, and category: starter, main course, dessert or beverage.
- AC2: Price greater than ₹0 and at most ₹10,000.
- AC3: Available for ordering by default.
- AC4: Adding to a restaurant that does not exist returns not found.

**US-06 Edit a dish** (restaurant manager)
- AC1: The same rules as US-05 apply to the new values.
- AC2: Changing price or name does not change any order already placed.

**US-07 Take a dish off sale** (restaurant manager)
- AC1: Can be switched between available and unavailable.
- AC2: Dishes are never deleted.
- AC3: An unavailable dish cannot be added to a new order.

**US-08 Browse a restaurant's menu** (customer)
- AC1: Filter by category, by a maximum price, and to show only available dishes.
- AC2: Sort by price or name, ascending or descending. Anything else is rejected.
- AC3: One page at a time, with total counts.
- AC4: The menu of a restaurant that does not exist returns not found.

## Sprint 1, Part B: customers and orders

**US-09 Sign up as a customer** (customer)
- AC1: Full name, email and phone are required. Email must be valid; phone must be 10 digits.
- AC2: An email can be registered only once, in any mix of upper and lower case; a repeat is a conflict.
- AC3: The date and time the customer joined are recorded.

**US-10 Place an order** (customer)
- AC1: Placed by one customer with one restaurant; lists the dishes and the quantity of each.
- AC2: 1 to 20 different dishes; each quantity 1 to 10.
- AC3: The same dish cannot appear twice.
- AC4: A customer or restaurant that does not exist returns not found.
- AC5: If the restaurant is closed, the order is rejected and the customer is told so.
- AC6: If any dish belongs to a different restaurant or is unavailable, the order is rejected and the response names the problem dishes.
- AC7: Stores each dish's name and price at the time of ordering, plus the line total (price × quantity).
- AC8: Delivery fee is ₹40 when the dishes cost less than ₹500, free from ₹500 upwards. Both values can be changed through configuration.
- AC9: Stores the dishes subtotal, delivery fee and total.
- AC10: Starts as Placed and records the date and time it was placed.

**US-11 View an order** (customer)
- AC1: Shows status, restaurant name, customer name, time placed, every dish with quantity, price and line total, and the subtotal, delivery fee and total.
- AC2: An order that does not exist returns not found.
- AC3: Fetched efficiently, without a separate query per dish.

**US-12 See my order history** (customer)
- AC1: Newest first, one page at a time.
- AC2: Filter by order status.
- AC3: Each entry shows restaurant name, number of dishes, total, status and when it was placed, not the full dish list.
- AC4: A customer who does not exist returns not found; a customer with no orders gets an empty list.

**US-13 Move an order forward** (restaurant manager)
- AC1: Placed → Preparing → Out for delivery → Delivered, one step at a time.
- AC2: Skipping a step or going backwards is a conflict.
- AC3: A delivered or cancelled order cannot change status.
- AC4: The time of the last status change is recorded.

**US-14 Cancel an order** (customer)
- AC1: Only while Placed; the status becomes Cancelled.
- AC2: Cancelling in any other status is a conflict, and the response says why.
- AC3: An order that does not exist returns not found.

## Sprint 2: changes after release

Start only after every Sprint 1 story is done. Sprint 1 is treated as live: the existing database and its data must be upgraded, never recreated.

**US-15 Vegetarian dishes** (customer)
- AC1: Managers can mark a dish as vegetarian when adding or editing it.
- AC2: Every dish that existed before is treated as not vegetarian, with no data lost.
- AC3: The menu shows whether each dish is vegetarian and can be filtered to vegetarian only.

**US-16 Reason for cancellation** (restaurant manager)
- AC1: Cancelling now requires a reason of up to 250 characters; without one it is rejected.
- AC2: The reason and time of cancellation are stored with the order.
- AC3: Order details show both for cancelled orders.
- AC4: Orders cancelled before this change remain valid, with no reason or time.

## Reference

| Dishes subtotal | Delivery fee | Order total |
|---|---|---|
| ₹320.00 | ₹40.00 | ₹360.00 |
| ₹499.99 | ₹40.00 | ₹539.99 |
| ₹500.00 | ₹0.00 | ₹500.00 |

| Status | When |
|---|---|
| 400 | The request itself is invalid: missing or malformed fields, values outside limits, unsupported sort field, no dishes or more than 20, quantity outside 1 to 10, the same dish twice, missing or over-long cancellation reason |
| 404 | The restaurant, customer or order asked for does not exist |
| 409 | Duplicate email; a status change that skips a step, goes backwards or starts from a final status; cancelling an order no longer Placed |
| 422 | Valid request blocked by a business rule: restaurant closed, or a dish belongs to another restaurant or is unavailable |

The 400/422 split is this assignment's convention and must be noted in the README.

## Non-functional requirements

1. One global exception handler (`IExceptionHandler`) maps domain exceptions to 404/409/422 and everything else to 500. No try/catch in controllers.
2. A generic `PagedResult<T>` and a generic `IQueryable<T>` paging extension method, used by all list endpoints.
3. Structured logging with `ILogger<T>` message templates for order placed, status changed and unexpected errors.
4. Unit tests.
5. Integration tests.

## What to submit (within 2 weeks of receiving the assignment)

- A Git repository with a history of commits.
- A README explaining how to run the API and tests from a fresh clone, with a short design note.
- A `.http` file or Postman collection exercising every user story, including failure cases.
- **Fresh-clone rule:** starts from a fresh clone using Docker for PostgreSQL, applies its migrations, and comes with sample restaurants, dishes and customers.
