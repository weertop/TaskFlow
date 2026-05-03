import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

/**
 * Componente para estado vacio.
 * Muestra un icono, mensaje y texto secundario cuando una lista no tiene datos.
 * Mejora la UX al dar feedback visual en lugar de solo una lista vacia.
 */
@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="text-center py-16">
      <div class="text-5xl mb-4">{{ icon }}</div>
      <h3 class="text-lg font-medium text-gray-900 mb-2">{{ title }}</h3>
      <p class="text-sm text-gray-500">{{ description }}</p>
    </div>
  `,
})
export class EmptyStateComponent {
  @Input() icon = '📋';
  @Input() title = 'Sin elementos';
  @Input() description = 'No hay datos para mostrar en este momento.';
}
