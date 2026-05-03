import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { ProjectService } from '../../../services/project.service';
import { TaskService } from '../../../services/task.service';
import { Project } from '../../../models/project.models';
import { TaskItem } from '../../../models/task.models';
import { StatusLabelPipe, PriorityLabelPipe } from '../../../shared/pipes/status.pipe';

@Component({
  selector: 'app-project-detail',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatButtonModule, MatIconModule, MatChipsModule,
    MatProgressSpinnerModule, MatTableModule,
    StatusLabelPipe, PriorityLabelPipe,
  ],
  template: `
    <div class="spinner-container" *ngIf="isLoading()">
      <mat-spinner diameter="40" />
    </div>

    <ng-container *ngIf="!isLoading() && project()">
      <a routerLink="/projects" class="flex items-center gap-1 text-sm text-indigo-600 mb-4">
        <mat-icon class="!text-base">arrow_back</mat-icon> Volver a proyectos
      </a>

      <mat-card class="mb-6">
        <mat-card-header>
          <mat-card-title class="!text-2xl">{{ project()!.name }}</mat-card-title>
          <mat-card-subtitle>Creado por {{ project()!.ownerUsername }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p class="text-gray-600">{{ project()!.description }}</p>
        </mat-card-content>
        <mat-card-actions class="gap-2 px-4 pb-4">
          <a mat-stroked-button [routerLink]="['/projects', project()!.id, 'edit']">
            <mat-icon>edit</mat-icon> Editar
          </a>
          <a mat-raised-button color="primary" routerLink="/tasks/new">
            <mat-icon>add</mat-icon> Nueva tarea
          </a>
        </mat-card-actions>
      </mat-card>

      <h2 class="text-lg font-semibold mb-3 flex items-center gap-2">
        <mat-icon>task</mat-icon> Tareas ({{ tasks().length }})
      </h2>

      <div class="spinner-container" *ngIf="loadingTasks()">
        <mat-spinner diameter="30" />
      </div>

      <div *ngIf="!loadingTasks() && tasks().length === 0" class="text-center py-8 text-gray-400">
        <mat-icon class="text-5xl">task_alt</mat-icon>
        <p>Este proyecto no tiene tareas.</p>
      </div>

      <div *ngIf="!loadingTasks() && tasks().length > 0" class="space-y-2">
        <mat-card *ngFor="let task of tasks()" class="flex flex-row items-center justify-between p-4">
          <div>
            <p class="font-medium">{{ task.title }}</p>
            <div class="flex gap-2 mt-1">
              <mat-chip [class]="'mat-chip-' + task.status.toLowerCase()" class="!text-xs">
                {{ task.status | statusLabel }}
              </mat-chip>
              <mat-chip [class]="'mat-chip-' + task.priority.toLowerCase()" class="!text-xs">
                {{ task.priority | priorityLabel }}
              </mat-chip>
            </div>
          </div>
          <span class="text-xs text-gray-400">{{ task.assignedToUsername || 'Sin asignar' }}</span>
        </mat-card>
      </div>
    </ng-container>
  `,
})
export class ProjectDetailComponent implements OnInit {
  project = signal<Project | null>(null);
  tasks = signal<TaskItem[]>([]);
  isLoading = signal(true);
  loadingTasks = signal(true);

  constructor(
    private route: ActivatedRoute,
    private projectService: ProjectService,
    private taskService: TaskService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.projectService.getById(id).subscribe({
        next: (p) => { this.project.set(p); this.isLoading.set(false); },
        error: () => this.isLoading.set(false),
      });
      this.taskService.getByProject(id, 1, 50).subscribe({
        next: (r) => { this.tasks.set(r.items); this.loadingTasks.set(false); },
        error: () => this.loadingTasks.set(false),
      });
    }
  }
}
