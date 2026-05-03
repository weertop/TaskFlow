import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ProjectService } from '../../../services/project.service';
import { Project } from '../../../models/project.models';

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatCardModule, MatButtonModule, MatIconModule,
    MatPaginatorModule, MatProgressSpinnerModule,
  ],
  template: `
    <div class="flex justify-between items-center mb-6">
      <h1 class="text-2xl font-bold flex items-center gap-2">
        <mat-icon class="text-indigo-600">folder</mat-icon> Proyectos
      </h1>
      <a mat-raised-button color="primary" routerLink="/projects/new">
        <mat-icon>add</mat-icon> Nuevo proyecto
      </a>
    </div>

    <div class="spinner-container" *ngIf="isLoading()">
      <mat-spinner diameter="40" />
    </div>

    <div *ngIf="!isLoading() && projects().length === 0" class="text-center py-16">
      <mat-icon class="text-6xl text-gray-300">folder_off</mat-icon>
      <p class="text-gray-500 mt-4">Sin proyectos. Crea tu primer proyecto.</p>
    </div>

    <div *ngIf="!isLoading() && projects().length > 0" class="grid md:grid-cols-2 lg:grid-cols-3 gap-4">
      <mat-card
        *ngFor="let project of projects()"
        class="metric-card cursor-pointer hover:shadow-lg"
        [routerLink]="['/projects', project.id]"
      >
        <mat-card-header>
          <mat-icon mat-card-avatar class="text-indigo-500">folder</mat-icon>
          <mat-card-title class="!text-lg">{{ project.name }}</mat-card-title>
          <mat-card-subtitle>{{ project.ownerUsername }}</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p class="text-sm text-gray-500 line-clamp-2">{{ project.description || 'Sin descripcion' }}</p>
        </mat-card-content>
        <mat-card-actions class="flex justify-between text-xs text-gray-400 px-4 pb-2">
          <span class="flex items-center gap-1"><mat-icon class="!text-base">task</mat-icon>{{ project.tasksCount }} tareas</span>
          <span>{{ project.createdAt | date:'shortDate' }}</span>
        </mat-card-actions>
      </mat-card>
    </div>

    <mat-paginator
      *ngIf="totalCount() > pageSize"
      [length]="totalCount()"
      [pageSize]="pageSize"
      [pageIndex]="currentPage() - 1"
      (page)="onPageChange($event)"
      class="mt-4"
    />
  `,
})
export class ProjectListComponent implements OnInit {
  projects = signal<Project[]>([]);
  isLoading = signal(true);
  currentPage = signal(1);
  totalCount = signal(0);
  pageSize = 9;

  constructor(private projectService: ProjectService) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.isLoading.set(true);
    this.projectService.getAll(this.currentPage(), this.pageSize).subscribe({
      next: (res) => {
        this.projects.set(res.items);
        this.totalCount.set(res.totalCount);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  onPageChange(event: PageEvent): void {
    this.currentPage.set(event.pageIndex + 1);
    this.loadProjects();
  }
}
