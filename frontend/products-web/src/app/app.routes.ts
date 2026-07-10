import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { unsavedChangesGuard } from './core/guards/unsaved-changes-guard';
import { AppShellComponent } from './layout/app-shell/app-shell';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login').then(m => m.LoginComponent)
  },
  {
    path: '',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard').then(m => m.DashboardComponent), title: 'Dashboard' },
      { path: 'products', loadComponent: () => import('./features/products/product-list/product-list').then(m => m.ProductListComponent), title: 'Products' },
      { path: 'products/new', loadComponent: () => import('./features/products/product-form/product-form').then(m => m.ProductFormComponent), canDeactivate: [unsavedChangesGuard], title: 'Add Product' },
      { path: 'products/:id', loadComponent: () => import('./features/products/product-details/product-details').then(m => m.ProductDetailsComponent), title: 'Product Details' },
      { path: 'products/:id/edit', loadComponent: () => import('./features/products/product-form/product-form').then(m => m.ProductFormComponent), canDeactivate: [unsavedChangesGuard], title: 'Edit Product' },
      { path: 'inventory', loadComponent: () => import('./features/products/product-list/product-list').then(m => m.ProductListComponent), title: 'Inventory' },
      { path: 'profile', loadComponent: () => import('./features/profile/profile').then(m => m.ProfileComponent), title: 'Profile' },
      { path: 'settings', loadComponent: () => import('./features/settings/settings').then(m => m.SettingsComponent), title: 'Settings' }
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
