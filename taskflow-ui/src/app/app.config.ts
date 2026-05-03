import { ApplicationConfig } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { errorInterceptor } from './core/interceptors/error.interceptor';

/*
 * Configuracion de la aplicacion Angular Standalone con Material.
 *
 * NOVEDADES v2:
 * - provideAnimations(): requerido por Angular Material (ripples, dialog, snackbar)
 * - provideHttpClient con interceptores funcionales (estilo moderno)
 *
 * Los interceptores se ejecutan en orden:
 * 1. authInterceptor: agrega Authorization Bearer {token}
 * 2. errorInterceptor: captura errores HTTP globalmente y muestra snackbar
 */
export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([authInterceptor, errorInterceptor])),
    provideAnimations(),
  ],
};
