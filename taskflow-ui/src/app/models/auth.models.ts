/**
 * Interfaces de modelo para el frontend.
 *
 * Estas interfaces reflejan los DTOs del backend.
 * Mantener la consistencia con el backend es crucial para
 * que TypeScript pueda detectar errores de tipo en tiempo de compilacion.
 *
 * CONVENCION:
 * - Las interfaces tienen los mismos nombres que los DTOs del backend
 * - Se usan sufijos descriptivos (Dto, Request, Response) para claridad
 */

export interface AuthResponse {
  token: string;
  username: string;
  email: string;
  role: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  confirmPassword: string;
}
