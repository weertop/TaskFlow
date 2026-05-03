import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { TaskService } from '../../../services/task.service';
import { ProjectService } from '../../../services/project.service';
import { Project } from '../../../models/project.models';

@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatCardModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatSelectModule,
    MatDatepickerModule, MatNativeDateModule, MatProgressBarModule,
    MatSnackBarModule,
  ],
  template: `
    <a routerLink="/tasks" class="flex items-center gap-1 text-sm text-indigo-600 mb-4">
      <mat-icon class="!text-base">arrow_back</mat-icon> Volver
    </a>

    <h1 class="text-2xl font-bold mb-6">
      {{ isEditing ? 'Editar tarea' : 'Nueva tarea' }}
    </h1>

    <mat-card>
      <mat-progress-bar *ngIf="isLoading()" mode="indeterminate" />
      <mat-card-content class="!pt-6">
        <form [formGroup]="taskForm" (ngSubmit)="onSubmit()" class="flex flex-col gap-4">
          <mat-form-field appearance="outline">
            <mat-label>Titulo</mat-label>
            <input matInput formControlName="title" placeholder="Nombre de la tarea" />
            <mat-error>Titulo requerido (max 200)</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Descripcion</mat-label>
            <textarea matInput formControlName="description" rows="3"></textarea>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Proyecto</mat-label>
            <mat-select formControlName="projectId">
              <mat-option value="" disabled>Selecciona un proyecto</mat-option>
              <mat-option *ngFor="let p of projects()" [value]="p.id">{{ p.name }}</mat-option>
            </mat-select>
            <mat-error>Selecciona un proyecto</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Prioridad</mat-label>
            <mat-select formControlName="priority">
              <mat-option value="Low">Baja</mat-option>
              <mat-option value="Medium">Media</mat-option>
              <mat-option value="High">Alta</mat-option>
              <mat-option value="Critical">Critica</mat-option>
            </mat-select>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Fecha limite</mat-label>
            <input matInput [matDatepicker]="picker" formControlName="dueDate" />
            <mat-datepicker-toggle matSuffix [for]="picker" />
            <mat-datepicker #picker />
          </mat-form-field>

          <div *ngIf="serverError()" class="p-3 bg-red-50 border border-red-200 rounded text-sm text-red-700">
            {{ serverError() }}
          </div>

          <div class="flex gap-3 justify-end">
            <a mat-stroked-button routerLink="/tasks">Cancelar</a>
            <button mat-raised-button color="primary" type="submit" [disabled]="taskForm.invalid || isLoading()">
              {{ isEditing ? 'Guardar cambios' : 'Crear tarea' }}
            </button>
          </div>
        </form>
      </mat-card-content>
    </mat-card>
  `,
})
export class TaskFormComponent implements OnInit {
  taskForm: FormGroup;
  isEditing = false;
  private taskId: string | null = null;
  projects = signal<Project[]>([]);
  isLoading = signal(false);
  serverError = signal('');

  constructor(
    private fb: FormBuilder,
    private taskService: TaskService,
    private projectService: ProjectService,
    private route: ActivatedRoute,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.taskForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: [''],
      projectId: ['', Validators.required],
      priority: ['Medium', Validators.required],
      dueDate: [null],
    });
  }

  ngOnInit(): void {
    this.projectService.getAll(1, 50).subscribe({
      next: (r) => this.projects.set(r.items),
    });

    this.taskId = this.route.snapshot.paramMap.get('id');
    if (this.taskId) {
      this.isEditing = true;
      this.taskService.getById(this.taskId).subscribe({
        next: (t) =>
          this.taskForm.patchValue({
            title: t.title,
            description: t.description,
            projectId: t.projectId,
            priority: t.priority,
            dueDate: t.dueDate ? new Date(t.dueDate) : null,
          }),
      });
    }
  }

  onSubmit(): void {
    if (this.taskForm.invalid) return;
    this.isLoading.set(true);
    this.serverError.set('');

    const data = {
      ...this.taskForm.value,
      dueDate: this.taskForm.value.dueDate?.toISOString?.() ?? null,
    };

    const req = this.isEditing
      ? this.taskService.update(this.taskId!, {
          title: data.title,
          description: data.description,
          priority: data.priority,
          status: 'Todo',
          dueDate: data.dueDate,
          assignedToId: null,
        })
      : this.taskService.create(data);

    req.subscribe({
      next: () => {
        this.snackBar.open(
          this.isEditing ? 'Tarea actualizada' : 'Tarea creada',
          'OK',
          { duration: 3000 }
        );
        this.router.navigate(['/tasks']);
      },
      error: (err) => {
        this.serverError.set(err.message);
        this.isLoading.set(false);
      },
    });
  }
}
