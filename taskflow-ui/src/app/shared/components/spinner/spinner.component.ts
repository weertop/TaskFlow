import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

/**
 * Componente de carga reutilizable.
 * Muestra un spinner animado con un mensaje opcional.
 * Se usa mientras se cargan datos del backend.
 */
@Component({
  selector: 'app-spinner',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="flex flex-col items-center justify-center py-12">
      <div class="spinner"></div>
      <p *ngIf="message" class="mt-4 text-sm text-gray-500">{{ message }}</p>
    </div>
  `,
})
export class SpinnerComponent {
  @Input() message = 'Cargando...';
}
