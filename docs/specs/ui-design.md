# QuickBite UI design

A premium food discovery platform: elegant restaurant branding with a fresh, natural feel. Calm, warm and uncluttered.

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

Input outlines use a darker neutral, `#8B948D`, so the edge of a field is easy to see on white.

Order status badges use a pastel background with dark text: Placed blue, Preparing amber, Out for delivery lavender, Delivered green, Cancelled red.

## Type

Playfair Display for headings, Inter for everything else. Buttons and navigation use Inter at medium weight. Both fonts are served by the app itself.

## Shape and movement

- Cards: 16px corners, thin border, soft shadow, a small lift on hover when clickable
- Buttons and inputs: 10px corners, at least 44px tall
- Lucide line icons
- Movement is switched off for people who ask their device for less of it

## Reusable parts

| Part | Where |
|---|---|
| `btn` with `btn-primary`, `btn-secondary`, `btn-outline` or `btn-danger` | `styles.css` |
| `card`, `field`, `field-label`, `field-error`, `badge`, `alert-error`, `alert-success`, `page` | `styles.css` |
| Open badge, page buttons, load error, not found | `frontend/src/app/shared` |

## Photos

The API has no restaurant photos, so the app picks one of its own by restaurant number. They come from Unsplash and are illustrations, not the restaurants' real food. Closed restaurants are shown in grey.
