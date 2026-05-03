import { Component, computed, inject, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from './core/services/auth.service';
import { BreakpointObserver, Breakpoints } from '@angular/cdk/layout';
import { map } from 'rxjs/operators';
import { toSignal } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';

/**
 * Componente raiz con Material Design.
 *
 * NOVEDADES v2:
 * - mat-toolbar + mat-sidenav: navegacion responsiva
 * - BreakpointObserver: sidebar en desktop, drawer en mobile
 * - toSignal(): conversion de Observable a Signal (Angular 16+)
 */
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    CommonModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule,
    MatSidenavModule,
    MatListModule,
    MatDividerModule,
  ],
  template: `
    <!-- Sidenav Container -->
    <mat-sidenav-container class="sidenav-container">
      <!-- Sidebar (solo mobile) -->
      <mat-sidenav
        #sidenav
        mode="over"
        [fixedInViewport]="true"
        class="sidenav"
      >
        <div class="sidenav-header">
          <h2 class="text-xl font-bold text-indigo-700 p-4">TaskFlow</h2>
        </div>
        <mat-nav-list>
          <a mat-list-item routerLink="/dashboard" routerLinkActive="active-link" (click)="sidenav.close()">
            <mat-icon matListItemIcon>dashboard</mat-icon>
            Dashboard
          </a>
          <a mat-list-item routerLink="/projects" routerLinkActive="active-link" (click)="sidenav.close()">
            <mat-icon matListItemIcon>folder</mat-icon>
            Proyectos
          </a>
          <a mat-list-item routerLink="/tasks" routerLinkActive="active-link" (click)="sidenav.close()">
            <mat-icon matListItemIcon>task</mat-icon>
            Tareas
          </a>
        </mat-nav-list>
      </mat-sidenav>

      <mat-sidenav-content>
        <!-- Toolbar -->
        <mat-toolbar color="primary" *ngIf="authService.isAuthenticated()">
          <button
            mat-icon-button
            *ngIf="isHandset()"
            (click)="sidenav.toggle()"
            aria-label="Menu"
          >
            <mat-icon>menu</mat-icon>
          </button>
          <span class="text-xl font-bold tracking-tight cursor-pointer" routerLink="/dashboard">
            TaskFlow
          </span>
          <span class="flex-1"></span>

          <!-- Navegacion desktop -->
          <nav *ngIf="!isHandset()" class="flex gap-2">
            <a mat-button routerLink="/dashboard" routerLinkActive="mat-accent">
              <mat-icon class="mr-1">dashboard</mat-icon>
              Dashboard
            </a>
            <a mat-button routerLink="/projects" routerLinkActive="mat-accent">
              <mat-icon class="mr-1">folder</mat-icon>
              Proyectos
            </a>
            <a mat-button routerLink="/tasks" routerLinkActive="mat-accent">
              <mat-icon class="mr-1">task</mat-icon>
              Tareas
            </a>
          </nav>

          <button mat-button [matMenuTriggerFor]="userMenu">
            <mat-icon>account_circle</mat-icon>
            {{ authService.getUsername() }}
            <mat-icon iconPositionEnd>arrow_drop_down</mat-icon>
          </button>
          <mat-menu #userMenu="matMenu">
            <button mat-menu-item disabled>
              <mat-icon>person</mat-icon>
              {{ authService.getUsername() }}
            </button>
            <mat-divider></mat-divider>
            <button mat-menu-item (click)="logout()">
              <mat-icon color="warn">exit_to_app</mat-icon>
              Cerrar sesion
            </button>
          </mat-menu>
        </mat-toolbar>

        <!-- Contenido principal -->
        <main class="p-4 md:p-6 max-w-7xl mx-auto">
          <router-outlet />
        </main>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `,
  styles: [
    `
      .sidenav-container {
        min-height: 100vh;
      }
      .sidenav {
        width: 260px;
        background: #fafafa;
      }
      .sidenav-header {
        border-bottom: 1px solid #e0e0e0;
      }
      .active-link {
        background: rgba(63, 81, 181, 0.12) !important;
        color: #3f51b5 !important;
      }
    `,
  ],
})
export class AppComponent {
  authService = inject(AuthService);
  private router = inject(Router);
  private breakpointObserver = inject(BreakpointObserver);

  /** Detecta si es dispositivo movil (ancho < 768px) */
  isHandset = toSignal(
    this.breakpointObserver
      .observe([Breakpoints.Handset, Breakpoints.TabletPortrait])
      .pipe(map((result) => result.matches)),
    { initialValue: false }
  );

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/auth/login']);
  }
}
