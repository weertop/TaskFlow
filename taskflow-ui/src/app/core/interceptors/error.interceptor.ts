import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { MatSnackBar } from '@angular/material/snack-bar';

/**
 * Interceptor global de errores HTTP.
 *
 * NOVEDADES v2:
 * - Usa MatSnackBar para notificaciones visuales (antes solo console.error)
 * - Centraliza el manejo de errores para todos los componentes
 *
 * CADA CODIGO DE ERROR SE MANEJA DIFERENTE:
 * - 401: Sesion expirada -> redirige a login
 * - 403: Sin permisos -> snackbar
 * - 404: No encontrado -> snackbar
 * - 422: Datos invalidos -> snackbar con mensaje del servidor
 * - 429: Rate limit -> snackbar (nuevo en v2)
 * - 5xx: Error del servidor -> snackbar generico
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const snackBar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'Ha ocurrido un error inesperado.';

      switch (error.status) {
        case 0:
          message = 'No se pudo conectar con el servidor. Verifica tu conexion.';
          break;
        case 401:
          message = 'Sesion expirada. Inicia sesion nuevamente.';
          authService.logout();
          router.navigate(['/auth/login']);
          break;
        case 403:
          message = 'No tienes permisos para esta accion.';
          break;
        case 404:
          message = 'El recurso no fue encontrado.';
          break;
        case 422:
          message = error.error?.error || 'Datos invalidos.';
          break;
        case 429:
          message = 'Demasiadas peticiones. Espera un momento.';
          break;
        case 500:
          message = 'Error interno del servidor.';
          break;
        default:
          message = error.error?.error || message;
      }

      // Notificar al usuario con SnackBar (Material)
      snackBar.open(message, 'Cerrar', {
        duration: 5000,
        horizontalPosition: 'end',
        verticalPosition: 'top',
        panelClass: ['error-snackbar'],
      });

      console.error(`[ErrorInterceptor] ${error.status}: ${message}`, error);
      return throwError(() => new Error(message));
    })
  );
};
