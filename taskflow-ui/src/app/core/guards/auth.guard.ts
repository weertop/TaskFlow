import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * Guard funcional de autenticacion.
 *
 * PROPOSITO: Proteger rutas que requieren usuario autenticado.
 * Si el usuario no esta autenticado, redirige a /auth/login.
 *
 * Guards funcionales (Angular 15+):
 * - Mas simples que los guards basados en clases
 * - Mejor inferencia de tipos
 * - Mas faciles de componer
 *
 * FLUJO:
 * 1. Usuario intenta acceder a /dashboard
 * 2. authGuard verifica si hay token
 * 3. Si hay token -> permite acceso
 * 4. Si no hay token -> redirige a login
 */
export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  router.navigate(['/auth/login']);
  return false;
};
