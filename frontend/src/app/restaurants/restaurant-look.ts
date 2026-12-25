const photos = ['curry', 'dosa', 'biryani', 'tikka', 'salmon', 'wraps', 'pizza', 'salad', 'pasta'];
const colours = ['bg-coral', 'bg-mint', 'bg-saffron', 'bg-herb', 'bg-sky', 'bg-plum'];

/**
 * QuickBite does not store restaurant photos, so each restaurant gets one of ours and a colour to go with it.
 * The same restaurant always looks the same.
 */
export function restaurantLook(id: number) {
  return {
    photo: `images/food/${photos[(id - 1) % photos.length]}.jpg`,
    colour: colours[(id - 1) % colours.length],
  };
}
