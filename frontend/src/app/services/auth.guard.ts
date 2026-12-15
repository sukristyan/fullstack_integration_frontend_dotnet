import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

// Hanya boleh masuk kalau sudah login
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isLoggedIn()) {
    return true;
  }
  return router.parseUrl('/login');
};

// Hanya boleh masuk kalau role-nya Admin
export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.isLoggedIn()) {
    return router.parseUrl('/login');
  }
  if (auth.isAdmin()) {
    return true;
  }
  alert('Akses ditolak! Halaman ini hanya untuk Admin.');
  return router.parseUrl('/books');
};
