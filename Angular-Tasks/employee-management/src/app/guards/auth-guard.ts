import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from '../services/auth';

export const authGuard: CanActivateFn = (route) => {

  const auth = inject(Auth);
  const router = inject(Router);

  const requiredRole = route.data['role'];

  // Check whether user is logged in
  if (!auth.isLoggedIn()) {
    return router.createUrlTree(['/login']);
  }

  // Check user role
  if (requiredRole && !auth.hasRole(requiredRole)) {
    return router.createUrlTree(['/unauthorized']);
  }

  return true;
};
