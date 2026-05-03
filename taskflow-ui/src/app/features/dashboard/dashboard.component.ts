import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TaskService } from '../../services/task.service';
import { Dashboard } from '../../models/task.models';
import { TechFeedWidgetComponent } from './widgets/tech-feed-widget/tech-feed-widget.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatButtonModule, MatIconModule,
    MatProgressBarModule, MatProgressSpinnerModule,
    TechFeedWidgetComponent,
  ],
  template: `
    <h1 class="text-2xl font-bold mb-6 flex items-center gap-2">
      <mat-icon class="text-indigo-600">dashboard</mat-icon> Dashboard
    </h1>

    <div class="spinner-container" *ngIf="isLoading()">
      <mat-spinner diameter="50" />
    </div>

    <ng-container *ngIf="!isLoading() && dashboard() as d">
      <!-- Metric Cards -->
      <div class="grid grid-cols-2 md:grid-cols-5 gap-4 mb-8">
        <mat-card class="metric-card text-center !p-4">
          <p class="text-3xl font-bold text-indigo-600">{{ d.totalProjects }}</p>
          <p class="text-xs text-gray-500 mt-1">Proyectos</p>
        </mat-card>
        <mat-card class="metric-card text-center !p-4">
          <p class="text-3xl font-bold text-blue-600">{{ d.totalTasks }}</p>
          <p class="text-xs text-gray-500 mt-1">Total tareas</p>
        </mat-card>
        <mat-card class="metric-card text-center !p-4">
          <p class="text-3xl font-bold text-green-600">{{ d.completedTasks }}</p>
          <p class="text-xs text-gray-500 mt-1">Completadas</p>
        </mat-card>
        <mat-card class="metric-card text-center !p-4">
          <p class="text-3xl font-bold text-orange-600">{{ d.pendingTasks }}</p>
          <p class="text-xs text-gray-500 mt-1">Pendientes</p>
        </mat-card>
        <mat-card class="metric-card text-center !p-4">
          <p class="text-3xl font-bold text-red-600">{{ d.overdueTasks }}</p>
          <p class="text-xs text-gray-500 mt-1">Vencidas</p>
        </mat-card>
      </div>

      <div class="grid md:grid-cols-2 gap-6 mb-8">
        <!-- Tasks by Status -->
        <mat-card>
          <mat-card-header>
            <mat-card-title class="!text-base">Tareas por estado</mat-card-title>
          </mat-card-header>
          <mat-card-content class="space-y-3">
            <div *ngFor="let item of d.tasksByStatus" class="flex items-center gap-3">
              <span class="w-24 text-xs font-medium">{{ item.status }}</span>
              <mat-progress-bar
                mode="determinate"
                [value]="getPct(item.count, d.totalTasks)"
                class="flex-1"
                [color]="getStatusColor(item.status)"
              />
              <span class="text-xs text-gray-500 w-8 text-right">{{ item.count }}</span>
            </div>
          </mat-card-content>
        </mat-card>

        <!-- Tasks by Priority -->
        <mat-card>
          <mat-card-header>
            <mat-card-title class="!text-base">Tareas por prioridad</mat-card-title>
          </mat-card-header>
          <mat-card-content class="space-y-3">
            <div *ngFor="let item of d.tasksByPriority" class="flex items-center gap-3">
              <span class="w-24 text-xs font-medium">{{ item.priority }}</span>
              <mat-progress-bar
                mode="determinate"
                [value]="getPct(item.count, d.totalTasks)"
                class="flex-1"
                [color]="getPriorityColor(item.priority)"
              />
              <span class="text-xs text-gray-500 w-8 text-right">{{ item.count }}</span>
            </div>
          </mat-card-content>
        </mat-card>
      </div>

      <!-- Dev.to Tech Feed -->
      <app-tech-feed-widget />

      <!-- Quick Actions -->
      <div class="flex gap-4 mt-8">
        <a mat-raised-button color="primary" routerLink="/projects/new">
          <mat-icon>add</mat-icon> Nuevo proyecto
        </a>
        <a mat-stroked-button routerLink="/tasks/new">
          <mat-icon>add</mat-icon> Nueva tarea
        </a>
      </div>
    </ng-container>
  `,
})
export class DashboardComponent implements OnInit {
  dashboard = signal<Dashboard | null>(null);
  isLoading = signal(true);

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.taskService.getDashboard().subscribe({
      next: (d) => {
        this.dashboard.set(d);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  getPct(count: number, total: number): number {
    return total > 0 ? (count / total) * 100 : 0;
  }

  getStatusColor(status: string): 'primary' | 'accent' | 'warn' {
    if (status === 'Done') return 'primary';
    if (status === 'Cancelled') return 'warn';
    return 'accent';
  }

  getPriorityColor(p: string): 'primary' | 'accent' | 'warn' {
    if (p === 'Critical') return 'warn';
    if (p === 'High') return 'accent';
    return 'primary';
  }
}
