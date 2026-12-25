# Step 9: Vegetarian dishes

Story US-15, the first change after release. Design: [quickbite-design.md](../specs/quickbite-design.md), section 7.

| Part | Where | Tests |
|---|---|---|
| Upgrade | migration `AddDishIsVegetarian`: one new column, `false` for every existing dish | a database filled the way Sprint 1 left it is upgraded, and every row is compared before and after |
| Marking a dish | `isVegetarian` when adding and editing | left out when adding means not vegetarian; left out when editing keeps the label |
| Menu | `isVegetarian` on every dish, `vegetarianOnly` filter | alone, and with other filters; anything but true or false is 400 |
| Screens | the menu, the menu editor and the dish form | label, filter in the URL, checkbox reaches the API |

Leaving the label out of an edit keeps it, so a client from before this change cannot remove it by changing a price.

Sample dishes are labelled only in a new database. In one that already has dishes, they all start as not vegetarian, like any other existing dish.
