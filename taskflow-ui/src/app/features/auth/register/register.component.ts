import { Component, signal } from '@angular/core';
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

@Component({
  selector: 'app-register',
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
          <div class="text-4xl mb-2">🚀</div>
          <mat-card-title class="!text-2xl">Crear cuenta</mat-card-title>
          <mat-card-subtitle>Comienza a gestionar proyectos</mat-card-subtitle>
        </mat-card-header>

        <mat-card-content class="!pt-6">
          <form [formGroup]="registerForm" (ngSubmit)="onSubmit()" class="flex flex-col gap-4">
            <mat-form-field appearance="outline">
              <mat-label>Nombre de usuario</mat-label>
              <input matInput formControlName="username" placeholder="usuario123" />
              <mat-icon matPrefix>person</mat-icon>
              <mat-error>Minimo 3 caracteres</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput type="email" formControlName="email" placeholder="tu@email.com" />
              <mat-icon matPrefix>email</mat-icon>
              <mat-error>Email valido requerido</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Contrasena</mat-label>
              <input matInput type="password" formControlName="password" placeholder="Min. 8 caracteres" />
              <mat-icon matPrefix>lock</mat-icon>
              <mat-error>Minimo 8 caracteres: mayuscula, minuscula, numero, especial</mat-error>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>Confirmar contrasena</mat-label>
              <input matInput type="password" formControlName="confirmPassword" />
              <mat-icon matPrefix>lock</mat-icon>
              <mat-error *ngIf="registerForm.hasError('mismatch')">No coinciden</mat-error>
            </mat-form-field>

            <div *ngIf="serverError()" class="p-3 bg-red-50 border border-red-200 rounded text-sm text-red-700">
              {{ serverError() }}
            </div>

            <button mat-raised-button color="primary" type="submit" [disabled]="registerForm.invalid || isLoading()" class="!py-5">
              {{ isLoading() ? 'Registrando...' : 'Crear cuenta' }}
            </button>
          </form>

          <p class="text-center text-sm text-gray-500 mt-4">
            Ya tienes cuenta? <a routerLink="/auth/login" class="text-indigo-600">Inicia sesion</a>
          </p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
})
export class RegisterComponent {
  registerForm: FormGroup;
  isLoading = signal(false);
  serverError = signal('');

  constructor(
    private fb: FormBuilder,
    private http: HttpClient,
    private authService: AuthService,
    private router: Router
  ) {
    this.registerForm = this.fb.group(
      {
        username: ['', [Validators.required, Validators.minLength(3)]],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(8)]],
        confirmPassword: ['', Validators.required],
      },
      { validators: this.passwordsMatchValidator }
    );
  }

  private passwordsMatchValidator(g: FormGroup) {
    return g.get('password')?.value === g.get('confirmPassword')?.value
      ? null
      : { mismatch: true };
  }

  onSubmit(): void {
    if (this.registerForm.invalid) return;
    this.isLoading.set(true);
    this.serverError.set('');

    this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/register`, this.registerForm.value)
      .subscribe({
        next: (res) => {
          this.authService.setSession(res.token, res.username, res.email, res.role);
          this.router.navigate(['/dashboard']);
        },
        error: (err) => {
          this.serverError.set(err.message || 'Error al registrarse');
          this.isLoading.set(false);
        },
      });
  }
}
