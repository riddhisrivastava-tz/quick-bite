import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'restaurants' },
  {
    path: 'restaurants',
    title: 'Restaurants | QuickBite',
    loadComponent: () => import('./restaurants/restaurant-list').then((m) => m.RestaurantList),
  },
  {
    path: 'restaurants/:id',
    title: 'Restaurant | QuickBite',
    loadComponent: () => import('./restaurants/restaurant-page').then((m) => m.RestaurantPage),
  },
  {
    path: 'basket',
    title: 'Basket | QuickBite',
    loadComponent: () => import('./orders/basket-page').then((m) => m.BasketPage),
  },
  {
    path: 'orders',
    title: 'Your orders | QuickBite',
    loadComponent: () => import('./orders/order-history').then((m) => m.OrderHistory),
  },
  {
    path: 'orders/:id',
    title: 'Order | QuickBite',
    loadComponent: () => import('./orders/order-page').then((m) => m.OrderPage),
  },
  {
    path: 'sign-up',
    title: 'Sign up | QuickBite',
    loadComponent: () => import('./customers/sign-up').then((m) => m.SignUp),
  },
  {
    path: 'manage',
    title: 'Manage restaurants | QuickBite',
    loadComponent: () => import('./manage/manage-restaurants').then((m) => m.ManageRestaurants),
  },
  {
    path: 'manage/restaurants/:id',
    title: 'Edit menu | QuickBite',
    loadComponent: () => import('./manage/manage-menu').then((m) => m.ManageMenu),
  },
  {
    path: 'manage/orders/:id',
    title: 'Manage order | QuickBite',
    loadComponent: () => import('./manage/manage-order').then((m) => m.ManageOrder),
  },
  {
    path: 'admin/restaurants/new',
    title: 'Add a restaurant | QuickBite',
    loadComponent: () => import('./admin/add-restaurant').then((m) => m.AddRestaurant),
  },
  {
    path: '**',
    title: 'Page not found | QuickBite',
    loadComponent: () => import('./shared/not-found').then((m) => m.NotFound),
  },
];
