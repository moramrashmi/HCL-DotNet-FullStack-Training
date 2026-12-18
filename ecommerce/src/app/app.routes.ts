
import { Routes } from '@angular/router';

import { Login } from './login/login';
import { Register } from './register/register';
import { Cart } from './pages/cart/cart';
import { About } from './pages/about/about';
import { Contact } from './pages/contact/contact';
import { Dashboard } from './pages/dashboard/dashboard';
import { Products } from './pages/products/products';
import { Unauthorized } from './components/unauthorized/unauthorized';
import { NotFound } from './components/not-found/not-found';
import { userAuthGuard } from './guards/user-auth-guard';

export const routes: Routes = [
  { path: "", redirectTo: 'login', pathMatch: 'full' },
  { path: "login", component: Login },
  { path: "register", component: Register },
  { path: "cart", component: Cart },
  { path: "about", component: About },
  { path: "contact",
    canActivate: [userAuthGuard],
    data: { role: ["user"] },
    component: Contact },
  { path: "dashboard",
    canActivate: [userAuthGuard],
    data: { role: ["admin"] },
    component: Dashboard },
  { path: "products", component: Products },
  { path: "unauthorized", component: Unauthorized },
  { path: "**", component: NotFound },
  
];
