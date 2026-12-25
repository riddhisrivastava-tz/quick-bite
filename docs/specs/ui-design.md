# QuickBite UI design

A premium food discovery platform: elegant restaurant branding with a fresh, natural feel. Fresh, colourful and uncluttered.

The values below are CSS variables in [styles.css](../../frontend/src/styles.css). Screens use the variables, never raw colours.

## Colours

| Name | Value | Used for |
|---|---|---|
| Forest | `#164E3B` | Navigation, primary buttons, headings |
| Dark forest | `#103D2E` | Primary button hover |
| Sage | `#A7C4A0` | Secondary buttons, filters, selected states |
| Muted gold | `#C9A227` | Small decorative details only. Too light for text |
| Warm ivory | `#F5F1E8` | Page background |
| White | `#FFFFFF` | Cards, forms, dropdowns |
| Charcoal | `#202923` | Text |
| Green grey | `#647067` | Secondary text |
| Soft neutral | `#DDDCD4` | Card borders and dividers |
| Success | `#2D6A4F` | Open, success messages |
| Danger | `#DC2626` | Destructive buttons, errors |

Each restaurant also gets one fresh colour, used behind its photo and name: saffron `#FBE3A9`, coral `#FBD3C1`, herb `#D6E8B8`, mint `#C4E8DC`, sky `#CDE4F2` or plum `#EAD6EE`. Text on them is always charcoal or forest.

Input outlines use a darker neutral, `#8B948D`, so the edge of a field is easy to see on white.

Order status badges use a pastel background with dark text: Placed blue, Preparing amber, Out for delivery lavender, Delivered green, Cancelled red.

## Type

Playfair Display for headings, Inter for everything else. Buttons and navigation use Inter at medium weight. Both fonts are served by the app itself.

## Shape and movement

- Restaurant cards: 16px corners, filled with the restaurant's colour, photo set inside, a small lift on hover
- Menu: set like a printed menu, with a dotted gold line from each dish to its price
- Other cards: white, 16px corners, thin border, soft shadow
- Home page: one very large bowl, cut to its rim, on forest green. Nothing else competes with it
- Buttons and inputs: 10px corners, at least 44px tall
- Lucide line icons
- Movement is switched off for people who ask their device for less of it

## Reusable parts

| Part | Where |
|---|---|
| `btn` with `btn-primary`, `btn-secondary`, `btn-outline` or `btn-danger` | `styles.css` |
| `card`, `field`, `field-label`, `field-error`, `badge`, `alert-error`, `alert-success`, `page` | `styles.css` |
| Open badge, on/off switch, rupee amounts, page buttons, load error, not found | `frontend/src/app/shared` |

## Photos

The API has no restaurant photos, so the app picks one of its own, and a colour, by restaurant number. They come from Unsplash and are illustrations, not the restaurants' real food. Photos of closed restaurants are slightly faded.
