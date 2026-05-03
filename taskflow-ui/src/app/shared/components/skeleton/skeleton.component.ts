import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

/**
 * Skeleton loader: placeholder animado mientras se cargan datos.
 *
 * PROPOSITO: Mejorar la UX mostrando un placeholder en lugar de
 * un spinner o una pantalla en blanco. Usa animacion shimmer CSS.
 */
@Component({
  selector: 'app-skeleton',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div
      class="skeleton"
      [style.width]="width"
      [style.height]="height"
    ></div>
  `,
})
export class SkeletonComponent {
  @Input() width = '100%';
  @Input() height = '20px';
}
