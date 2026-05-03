import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SkeletonComponent } from '../../../../shared/components/skeleton/skeleton.component';
import { environment } from '../../../../../environments/environment';

/**
 * Widget que muestra articulos de Dev.to consumiendo la API del backend.
 *
 * PROPOSITO EDUCATIVO: Demostrar consumo de APIs externas via BFF pattern.
 *
 * PATRONES:
 * - BFF (Backend For Frontend): el frontend no llama a Dev.to directamente.
 *   Llama al backend (/api/devto/articles), que actua como intermediario.
 * - Estado de carga: skeleton loader mientras se obtienen los datos.
 * - Error handling: fallback graceful si la API falla.
 */
interface DevToArticle {
  title: string;
  url: string;
  description: string;
  publishedAt: string;
  tags: string[];
  reactions: number;
  comments: number;
}

@Component({
  selector: 'app-tech-feed-widget',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatChipsModule,
    MatIconModule,
    MatProgressSpinnerModule,
    SkeletonComponent,
  ],
  template: `
    <mat-card class="mb-6">
      <mat-card-header>
        <mat-card-title class="!text-base flex items-center gap-2">
          <mat-icon class="text-gray-500">rss_feed</mat-icon>
          Articulos de Dev.to
        </mat-card-title>
        <mat-card-subtitle>Noticias y tutoriales de programacion</mat-card-subtitle>
      </mat-card-header>

      <mat-card-content>
        <!-- Skeleton loading -->
        <div *ngIf="isLoading()" class="space-y-3">
          <app-skeleton *ngFor="let _ of [].constructor(3)" height="60px" />
        </div>

        <!-- Error -->
        <div
          *ngIf="error()"
          class="p-3 bg-orange-50 border border-orange-200 rounded text-sm text-orange-700"
        >
          No se pudieron cargar los articulos. El dashboard sigue funcionando.
        </div>

        <!-- Articles -->
        <div *ngIf="!isLoading() && !error() && articles().length > 0" class="space-y-4">
          <div
            *ngFor="let article of articles()"
            class="border-b border-gray-100 pb-3 last:border-0"
          >
            <a
              [href]="article.url"
              target="_blank"
              rel="noopener noreferrer"
              class="font-medium text-indigo-600 hover:underline text-sm"
            >
              {{ article.title }}
            </a>
            <p class="text-xs text-gray-500 mt-1 line-clamp-2">
              {{ article.description }}
            </p>
            <div class="flex gap-2 mt-2 items-center">
              <mat-chip
                *ngFor="let tag of article.tags.slice(0, 3)"
                class="!text-xs !h-5"
              >
                {{ tag }}
              </mat-chip>
              <span class="text-xs text-gray-400 ml-auto flex items-center gap-1">
                <mat-icon class="!text-xs">favorite</mat-icon>
                {{ article.reactions }}
                <mat-icon class="!text-xs ml-2">chat_bubble</mat-icon>
                {{ article.comments }}
              </span>
            </div>
          </div>
        </div>

        <!-- Empty -->
        <p
          *ngIf="!isLoading() && !error() && articles().length === 0"
          class="text-sm text-gray-400 text-center py-4"
        >
          Sin articulos disponibles.
        </p>
      </mat-card-content>

      <mat-card-actions>
        <a
          mat-button
          href="https://dev.to"
          target="_blank"
          rel="noopener noreferrer"
          class="text-xs"
        >
          Ver mas en Dev.to
          <mat-icon class="!text-sm">open_in_new</mat-icon>
        </a>
      </mat-card-actions>
    </mat-card>
  `,
})
export class TechFeedWidgetComponent implements OnInit {
  articles = signal<DevToArticle[]>([]);
  isLoading = signal(true);
  error = signal(false);

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadArticles();
  }

  /**
   * Carga articulos del backend (que a su vez llama a Dev.to).
   *
   * BFF PATTERN: El backend cachea respuestas y las limpia.
   * El frontend solo ve /api/devto, no la API externa.
   */
  private loadArticles(): void {
    this.isLoading.set(true);
    this.error.set(false);

    this.http
      .get<DevToArticle[]>(`${environment.apiUrl}/devto/articles?tag=dotnet&count=4`)
      .subscribe({
        next: (articles) => {
          this.articles.set(articles);
          this.isLoading.set(false);
        },
        error: () => {
          this.error.set(true);
          this.isLoading.set(false);
        },
      });
  }
}
