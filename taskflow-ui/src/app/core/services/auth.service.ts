import { Injectable } from '@angular/core';
import { Router } from '@angular/router';

/**
 * Servicio de autenticacion.
 *
 * RESPONSABILIDADES:
 * - Almacenar/recuperar token JWT del localStorage
 * - Verificar si el usuario esta autenticado
 * - Proveer datos del usuario logueado
 *
 * NOTA DE SEGURIDAD:
 * - localStorage es vulnerable a XSS. En produccion, considerar:
 *   - HttpOnly cookies para el token
 *   - BFF (Backend For Frontend) pattern
 * - Para este proyecto educativo, localStorage es aceptable
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly TOKEN_KEY = 'taskflow_token';
  private readonly USER_KEY = 'taskflow_user';

  constructor(private router: Router) {}

  /** Guarda el token y datos del usuario tras login exitoso */
  setSession(token: string, username: string, email: string, role: string): void {
    localStorage.setItem(this.TOKEN_KEY, token);
    localStorage.setItem(this.USER_KEY, JSON.stringify({ username, email, role }));
  }

  /** Obtiene el token JWT actual */
  getToken(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  /** Verifica si hay un token guardado (autenticado) */
  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  /** Obtiene el username del usuario logueado */
  getUsername(): string {
    const user = localStorage.getItem(this.USER_KEY);
    return user ? JSON.parse(user).username : '';
  }

  /** Cierra sesion: elimina token y datos del localStorage */
  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this.router.navigate(['/auth/login']);
  }
}
