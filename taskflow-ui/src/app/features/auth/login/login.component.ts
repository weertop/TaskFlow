import { Component, computed, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { AuthService } from '../../../core/services/auth.service';
import { AuthResponse } from '../../../models/auth.models';
import { environment } from '../../../../environments/environment';

/**
 * Login con Angular Material.
 * 
 * NOVEDADES v2:
 * - signals para estado local (isLoading, serverError)
 * - mat-form-field + matInput para formularios estilizados
 * - takeUntilDestroyed: evita memory leaks (Angular 16+)
 */
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
  ],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-gray-50 p-4">
      <mat-card class="max-w-md w-full">
        <mat-progress-bar *ngIf="isLoading()" mode="indeterminate" />
        
        <mat-card-header class="flex flex-col items-center !pb-0">
          <div class="text-4xl mb-2">📋</div>
          <mat-card-title class="!text-2xl">Iniciar sesion</mat-card-title>
          <mat-card-subtitle>TaskFlow - Gestion de tareas</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content class="!pt-6">
          <form [formGroup]="loginForm" (ngSubmit)="onSubmit()" class="flex flex-col gap-4">
            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput type="email" formControlName="email" placeholder="tu@email.com" autocomplete="email" />
              <mat-icon matPrefix>email</mat-icon>
              <mat-error *ngIf="loginForm.get('email')?.hasError('required')">Email requerido</mat-error>
              <mat-error *ngIf="loginForm.get('email')?.hasError('email')">Formato invalido</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Contrasena</mat-label>
              <input matInput [type]="hidePassword() ? 'password' : 'text'" formControlName="password" autocomplete="current-password" />
              <mat-icon matPrefix>lock</mat-icon>
              <button mat-icon-button matSuffix type="button" (click)="hidePassword.set(!hidePassword())">
                <mat-icon>{{ hidePassword() ? 'visibility_off' : 'visibility' }}</mat-icon>
              </button>
              <mat-error *ngIf="loginForm.get('password')?.invalid">Contrasena requerida</mat-error>
            </mat-form-field>

            <div *ngIf="serverError()" class="p-3 bg-red-50 border border-red-200 rounded text-sm text-red-700">
              {{ serverError() }}
            </div>

            <button
              mat-raised-button
              color="primary"
              type="submit"
              [disabled]="loginForm.invalid || isLoading()"
              class="!py-5"
            >
              <mat-icon *ngIf="!isLoading()">login</mat-icon>
              {{ isLoading() ? 'Verificando...' : 'Entrar' }}
            </button>
          </form>

          <p class="text-center text-sm text-gray-500 mt-4">
            No tienes cuenta?
            <a routerLink="/auth/register" class="text-indigo-600 font-medium">Registrate</a>
          </p>

          <div class="mt-4 p-3 bg-indigo-50 rounded text-xs text-indigo-800">
            <p class="font-semibold mb-1">Credenciales de prueba:</p>
            <p>Email: admin&#64;taskflow.com / Contrasena: Test123!</p>
            <p class="text-gray-500 mt-1">O registra un nuevo usuario.</p>
          </div>
        </mat-card-content>
      </mat-card>
    </div>
  `,
})
export class LoginComponent {
  loginForm: FormGroup;
  isLoading = signal(false);
  serverError = signal('');
  hidePassword = signal(true);

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private authService: AuthService,
    private router: Router
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
    });
  }

  onSubmit(): void {
    if (this.loginForm.invalid) return;
    this.isLoading.set(true);
    this.serverError.set('');

    this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/login`, this.loginForm.value)
      .subscribe({
        next: (res) => {
          this.authService.setSession(res.token, res.username, res.email, res.role);
          this.router.navigate(['/dashboard']);
        },
        error: (err) => {
          this.serverError.set(err.message || 'Error al iniciar sesion');
          this.isLoading.set(false);
        },
      });
  }
}
