import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

/*
 * Definicion de rutas de la aplicacion con lazy loading.
 * 
 * ESTRATEGIA DE CARGA:
 * - Las rutas de features se cargan bajo demanda (lazy loading)
 * - authGuard protege las rutas que requieren autenticacion
 * - withComponentInputBinding() permite recibir parametros de ruta como @Input()
 * 
 * BENEFICIOS DEL LAZY LOADING:
 * - El bundle inicial es mas pequeno (carga rapida)
 * - Las features se cargan solo cuando el usuario las visita
 * - Mejor experiencia en conexiones lentas
 */
export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full',
  },
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.routes').then((m) => m.AUTH_ROUTES),
  },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./features/dashboard/dashboard.component').then(
        (m) => m.DashboardComponent
      ),
    canActivate: [authGuard],
    title: 'Dashboard - TaskFlow',
  },
  {
    path: 'projects',
    loadChildren: () =>
      import('./features/projects/projects.routes').then(
        (m) => m.PROJECTS_ROUTES
      ),
    canActivate: [authGuard],
  },
  {
    path: 'tasks',
    loadChildren: () =>
      import('./features/tasks/tasks.routes').then((m) => m.TASKS_ROUTES),
    canActivate: [authGuard],
  },
];
