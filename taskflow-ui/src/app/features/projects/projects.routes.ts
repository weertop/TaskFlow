import { Routes } from '@angular/router';

export const PROJECTS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./project-list/project-list.component').then(
        (m) => m.ProjectListComponent
      ),
    title: 'Proyectos - TaskFlow',
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./project-form/project-form.component').then(
        (m) => m.ProjectFormComponent
      ),
    title: 'Nuevo proyecto - TaskFlow',
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./project-detail/project-detail.component').then(
        (m) => m.ProjectDetailComponent
      ),
    title: 'Detalle - TaskFlow',
  },
  {
    path: ':id/edit',
    loadComponent: () =>
      import('./project-form/project-form.component').then(
        (m) => m.ProjectFormComponent
      ),
    title: 'Editar proyecto - TaskFlow',
  },
];
