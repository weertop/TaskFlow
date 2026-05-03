import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { TaskService } from '../../../services/task.service';
import { TaskItem } from '../../../models/task.models';
import { StatusLabelPipe, PriorityLabelPipe } from '../../../shared/pipes/status.pipe';
import {
  Subject,
  debounceTime,
  distinctUntilChanged,
  switchMap,
  of,
} from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DestroyRef, inject } from '@angular/core';

/**
 * Lista de tareas con Angular Material y debounced filters.
 *
 * NOVEDADES v2:
 * - debounceTime: evita peticiones excesivas al cambiar filtros rapidamente.
 *   Sin esto, cada pulsacion de tecla dispararia una llamada HTTP.
 * - distinctUntilChanged: solo consulta si el filtro realmente cambio.
 * - takeUntilDestroyed: previene memory leaks al destruir el componente.
 * - mat-snack-bar: notificaciones de cambios de estado.
 */
@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink, FormsModule,
    MatCardModule, MatButtonModule, MatIconModule, MatChipsModule,
    MatFormFieldModule, MatSelectModule, MatProgressSpinnerModule,
    MatSnackBarModule,
    StatusLabelPipe, PriorityLabelPipe,
  ],
  template: `
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold flex items-center gap-2">
        <mat-icon class="text-indigo-600">task</mat-icon> Tareas
      </h1>
      <a mat-raised-button color="primary" routerLink="/tasks/new">
        <mat-icon>add</mat-icon> Nueva tarea
      </a>
    </div>

    <!-- Filtros con debounce -->
    <div class="flex gap-4 mb-6">
      <mat-form-field appearance="outline" class="w-48">
        <mat-label>Estado</mat-label>
        <mat-select [(ngModel)]="filterStatus" (selectionChange)="onFilterChange()">
          <mat-option value="">Todos</mat-option>
          <mat-option value="Todo">Por hacer</mat-option>
          <mat-option value="InProgress">En progreso</mat-option>
          <mat-option value="Review">En revision</mat-option>
          <mat-option value="Done">Completadas</mat-option>
          <mat-option value="Cancelled">Canceladas</mat-option>
        </mat-select>
      </mat-form-field>

      <mat-form-field appearance="outline" class="w-48">
        <mat-label>Prioridad</mat-label>
        <mat-select [(ngModel)]="filterPriority" (selectionChange)="onFilterChange()">
          <mat-option value="">Todas</mat-option>
          <mat-option value="Low">Baja</mat-option>
          <mat-option value="Medium">Media</mat-option>
          <mat-option value="High">Alta</mat-option>
          <mat-option value="Critical">Critica</mat-option>
        </mat-select>
      </mat-form-field>
    </div>

    <div class="spinner-container" *ngIf="isLoading()">
      <mat-spinner diameter="40" />
    </div>

    <div *ngIf="!isLoading() && tasks().length === 0" class="text-center py-16">
      <mat-icon class="text-6xl text-gray-300">task_alt</mat-icon>
      <p class="text-gray-500 mt-4">Sin tareas que coincidan con los filtros.</p>
    </div>

    <div *ngIf="!isLoading() && tasks().length > 0" class="space-y-2">
      <mat-card *ngFor="let task of tasks()" class="flex flex-col">
        <div class="flex items-center justify-between p-4">
          <div class="flex-1">
            <p class="font-medium">{{ task.title }}</p>
            <div class="flex gap-2 mt-1 items-center">
              <mat-chip class="!text-xs">{{ task.status | statusLabel }}</mat-chip>
              <mat-chip class="!text-xs">{{ task.priority | priorityLabel }}</mat-chip>
              <span class="text-xs text-gray-400">{{ task.projectName }}</span>
            </div>
          </div>
          <div class="flex items-center gap-3">
            <span class="text-xs text-gray-400">{{ task.assignedToUsername || 'Sin asignar' }}</span>
            <mat-form-field class="w-36 !text-xs" appearance="outline">
              <mat-select [ngModel]="task.status" (selectionChange)="changeStatus(task, $event.value)" class="!text-xs">
                <mat-option value="Todo">Por hacer</mat-option>
                <mat-option value="InProgress">En progreso</mat-option>
                <mat-option value="Review">En revision</mat-option>
                <mat-option value="Done">Completada</mat-option>
                <mat-option value="Cancelled">Cancelada</mat-option>
              </mat-select>
            </mat-form-field>
            <a mat-stroked-button [routerLink]="['/tasks', task.id, 'edit']" class="!text-xs">
              <mat-icon class="!text-sm">edit</mat-icon>
            </a>
          </div>
        </div>
      </mat-card>
    </div>
  `,
})
export class TaskListComponent implements OnInit {
  tasks = signal<TaskItem[]>([]);
  isLoading = signal(true);
  filterStatus = '';
  filterPriority = '';

  private filterSubject = new Subject<void>();
  private destroyRef = inject(DestroyRef);
  private snackBar = inject(MatSnackBar);

  constructor(private taskService: TaskService) {
    // DEBOUNCED SEARCH: cada vez que cambia un filtro, esperamos 300ms
    // antes de llamar al backend. Si el filtro cambia de nuevo en esos 300ms,
    // el temporizador se reinicia. Esto evita llamadas excesivas.
    this.filterSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => this.loadTasks());
  }

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks(): void {
    this.isLoading.set(true);
    this.taskService
      .getAll(1, 50, this.filterStatus || undefined, this.filterPriority || undefined)
      .subscribe({
        next: (res) => {
          this.tasks.set(res.items);
          this.isLoading.set(false);
        },
        error: () => this.isLoading.set(false),
      });
  }

  onFilterChange(): void {
    this.filterSubject.next();
  }

  changeStatus(task: TaskItem, newStatus: string): void {
    this.taskService.updateStatus(task.id, { newStatus }).subscribe({
      next: (updated) => {
        this.tasks.update((t) =>
          t.map((item) => (item.id === task.id ? updated : item))
        );
        this.snackBar.open('Estado actualizado', 'OK', { duration: 2000 });
      },
      error: () => {
        this.snackBar.open('Error al actualizar estado', 'Cerrar', { duration: 3000 });
      },
    });
  }
}
