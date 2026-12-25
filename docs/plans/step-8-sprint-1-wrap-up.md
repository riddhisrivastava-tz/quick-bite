# Step 8: Sprint 1 wrap-up

Every Sprint 1 story, business rule and technical requirement in [assignment.md](../assignment.md) checked against the code.

| Found | Fixed with |
|---|---|
| Nothing proved that order history is permanent | a test that the database refuses to delete a customer, restaurant or dish with orders |
| The README did not mention the `.http` file | a "Try every story" section |
| The README did not call the 400/422 split a convention | a sentence under the error table, and a short list of design decisions |

**Fresh-clone check:** clone, start PostgreSQL with Docker, start the API, check the sample data, send every request in `QuickBite.http` and compare each status with its title, run all tests, install and build the frontend.

**Tag:** `v1.0-sprint1`. From here the database is treated as live, so existing migrations are never edited.
