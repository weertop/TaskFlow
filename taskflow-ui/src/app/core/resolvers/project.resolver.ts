import { inject } from '@angular/core';
import { ResolveFn, ActivatedRouteSnapshot } from '@angular/router';
import { ProjectService } from '../../services/project.service';
import { Project } from '../../models/project.models';
import { catchError, of } from 'rxjs';

/**
 * Resolver para cargar datos del proyecto ANTES de navegar a la vista.
 *
 * PROBLEMA QUE RESUELVE:
 * Sin resolver: Navegas a /projects/123 -> Componente se monta -> Hace HTTP request ->
 * Muestra spinner -> Datos llegan -> Renderiza.
 * El usuario ve un "flash" de spinner cada vez.
 *
 * Con resolver: Navegas a /projects/123 -> El router NO navega hasta que el
 * resolver termina -> Los datos YA estan disponibles cuando el componente se monta.
 * El usuario ve la pagina directamente (o se queda en la anterior si falla).
 *
 * CUANDO USAR RESOLVERS:
 * - Datos necesarios para renderizar la pagina
 * - No queremos mostrar spinner/flash
 * - Queremos bloquear la navegacion si los datos no existen (ej: proyecto borrado)
 *
 * CUANDO NO USAR RESOLVERS:
 * - Datos que pueden cargarse en segundo plano
 * - Cuando la carga rapida es mas importante que evitar un spinner
 * - Si el resolver tarda mucho, la navegacion se siente lenta
 */
export const projectResolver: ResolveFn<Project | null> = (
  route: ActivatedRouteSnapshot
) => {
  const projectService = inject(ProjectService);
  const id = route.paramMap.get('id');

  if (!id) return of(null);

  return projectService.getById(id).pipe(
    catchError(() => of(null))
  );
};
