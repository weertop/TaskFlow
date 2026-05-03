import { Routes } from '@angular/router';

export const TASKS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./task-list/task-list.component').then((m) => m.TaskListComponent),
    title: 'Tareas - TaskFlow',
  },
  {
    path: 'new',
    loadComponent: () =>
      import('./task-form/task-form.component').then((m) => m.TaskFormComponent),
    title: 'Nueva tarea - TaskFlow',
  },
  {
    path: ':id/edit',
    loadComponent: () =>
      import('./task-form/task-form.component').then((m) => m.TaskFormComponent),
    title: 'Editar tarea - TaskFlow',
  },
];
