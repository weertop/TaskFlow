import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { ProjectService } from '../../../services/project.service';

@Component({
  selector: 'app-project-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatCardModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatProgressBarModule,
  ],
  template: `
    <a routerLink="/projects" class="flex items-center gap-1 text-sm text-indigo-600 mb-4">
      <mat-icon class="!text-base">arrow_back</mat-icon> Volver
    </a>

    <h1 class="text-2xl font-bold mb-6">
      {{ isEditing ? 'Editar proyecto' : 'Nuevo proyecto' }}
    </h1>

    <mat-card>
      <mat-progress-bar *ngIf="isLoading()" mode="indeterminate" />
      <mat-card-content class="!pt-6">
        <form [formGroup]="projectForm" (ngSubmit)="onSubmit()" class="flex flex-col gap-4">
          <mat-form-field appearance="outline">
            <mat-label>Nombre del proyecto</mat-label>
            <input matInput formControlName="name" placeholder="Ej: Plataforma E-Commerce" />
            <mat-error>El nombre debe tener entre 3 y 100 caracteres</mat-error>
          </mat-form-field>

          <mat-form-field appearance="outline">
            <mat-label>Descripcion</mat-label>
            <textarea matInput formControlName="description" rows="4" placeholder="Objetivo del proyecto..."></textarea>
            <mat-hint align="end">{{ projectForm.get('description')?.value?.length || 0 }}/500</mat-hint>
          </mat-form-field>

          <div *ngIf="serverError()" class="p-3 bg-red-50 border border-red-200 rounded text-sm text-red-700">
            {{ serverError() }}
          </div>

          <div class="flex gap-3 justify-end">
            <a mat-stroked-button routerLink="/projects">Cancelar</a>
            <button mat-raised-button color="primary" type="submit" [disabled]="projectForm.invalid || isLoading()">
              {{ isEditing ? 'Guardar cambios' : 'Crear proyecto' }}
            </button>
          </div>
        </form>
      </mat-card-content>
    </mat-card>
  `,
})
export class ProjectFormComponent implements OnInit {
  projectForm: FormGroup;
  isEditing = false;
  private projectId: string | null = null;
  isLoading = signal(false);
  serverError = signal('');

  constructor(
    private fb: FormBuilder,
    private projectService: ProjectService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.projectForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
      description: ['', Validators.maxLength(500)],
    });
  }

  ngOnInit(): void {
    this.projectId = this.route.snapshot.paramMap.get('id');
    if (this.projectId) {
      this.isEditing = true;
      this.projectService.getById(this.projectId).subscribe({
        next: (p) => this.projectForm.patchValue({ name: p.name, description: p.description }),
      });
    }
  }

  onSubmit(): void {
    if (this.projectForm.invalid) return;
    this.isLoading.set(true);
    this.serverError.set('');

    const data = this.projectForm.value;
    const req = this.isEditing
      ? this.projectService.update(this.projectId!, data)
      : this.projectService.create(data);

    req.subscribe({
      next: () => this.router.navigate(['/projects']),
      error: (err) => {
        this.serverError.set(err.message);
        this.isLoading.set(false);
      },
    });
  }
}
