import { Pipe, PipeTransform } from '@angular/core';

/**
 * Pipe para formatear el estado de una tarea en texto amigable.
 * Transforma "InProgress" -> "En progreso"
 *
 * PATRON PIPE:
 * - Puros: solo dependen de los inputs (optimizables por Angular)
 * - Reutilizables: se usan en templates con {{ valor | statusLabel }}
 */
@Pipe({ name: 'statusLabel', standalone: true })
export class StatusLabelPipe implements PipeTransform {
  private readonly statusMap: Record<string, string> = {
    Todo: 'Por hacer',
    InProgress: 'En progreso',
    Review: 'En revision',
    Done: 'Completada',
    Cancelled: 'Cancelada',
  };

  transform(value: string): string {
    return this.statusMap[value] ?? value;
  }
}

/** Pipe para formatear prioridad en espanol */
@Pipe({ name: 'priorityLabel', standalone: true })
export class PriorityLabelPipe implements PipeTransform {
  private readonly priorityMap: Record<string, string> = {
    Low: 'Baja',
    Medium: 'Media',
    High: 'Alta',
    Critical: 'Critica',
  };

  transform(value: string): string {
    return this.priorityMap[value] ?? value;
  }
}

/** Pipe para truncar texto largo con puntos suspensivos */
@Pipe({ name: 'truncate', standalone: true })
export class TruncatePipe implements PipeTransform {
  transform(value: string, limit = 100): string {
    if (!value) return '';
    return value.length > limit ? value.substring(0, limit) + '...' : value;
  }
}
