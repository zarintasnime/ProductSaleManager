import { Routes } from '@angular/router';

/**
 * Every page is lazily loaded, so the initial bundle only carries the shell.
 * `withComponentInputBinding()` (see app.config.ts) feeds `:id` straight into
 * the ProductForm component as a signal input.
 */
export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'dashboard',
  },
  {
    path: 'dashboard',
    title: 'Overview · Shelf',
    loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard),
  },
  {
    path: 'products',
    title: 'Products · Shelf',
    loadComponent: () =>
      import('./features/products/pages/product-list/product-list').then((m) => m.ProductList),
  },
  {
    path: 'products/new',
    title: 'New product · Shelf',
    loadComponent: () =>
      import('./features/products/pages/product-form/product-form').then((m) => m.ProductForm),
  },
  {
    path: 'products/:id/edit',
    title: 'Edit product · Shelf',
    loadComponent: () =>
      import('./features/products/pages/product-form/product-form').then((m) => m.ProductForm),
  },
  {
    path: '**',
    title: 'Not found · Shelf',
    loadComponent: () => import('./features/not-found/not-found').then((m) => m.NotFound),
  },
];
