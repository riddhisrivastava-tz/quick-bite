const photos = ['curry', 'idli', 'biryani', 'naan', 'platter', 'samosa', 'dining'];

/**
 * QuickBite does not store restaurant photos, so each restaurant gets one of ours.
 * The same restaurant always gets the same photo.
 */
export function restaurantPhoto(id: number): string {
  return `images/food/${photos[(id - 1) % photos.length]}.jpg`;
}
