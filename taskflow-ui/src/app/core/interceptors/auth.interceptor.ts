import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

/**
 * Interceptor HTTP para agregar el token JWT a todas las peticiones.
 *
 * PROPOSITO: Evitar que cada servicio tenga que agregar manualmente
 * el header Authorization. El interceptor lo hace automaticamente.
 *
 * FLUJO:
 * 1. Intercepta la peticion HTTP saliente
 * 2. Obtiene el token del AuthService
 * 3. Si existe token, clona la peticion y agrega el header
 * 4. Pasa la peticion (original o clonada) al siguiente interceptor/backend
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
    return next(cloned);
  }

  return next(req);
};
