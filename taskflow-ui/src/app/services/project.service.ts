/**
 * Servicio HTTP para proyectos.
 *
 * PATRONES:
 * - HttpClient inyectado (DI)
 * - Observables: todas las operaciones HTTP retornan Observable<T>
 * - Tipado fuerte: cada metodo declara su tipo de retorno
 *
 * OBSERVABLES vs PROMISES:
 * - Usamos Observables (RxJS) porque:
 *   1. Son cancelables (unsubscribe)
 *   2. Soportan operadores (map, filter, retry)
 *   3. Son el estandar en Angular
 */

import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Project, CreateProjectRequest, UpdateProjectRequest, PagedResponse } from '../../models/project.models';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  private apiUrl = `${environment.apiUrl}/projects`;

  constructor(private http: HttpClient) {}

  /** Obtiene proyectos paginados */
  getAll(page = 1, pageSize = 10): Observable<PagedResponse<Project>> {
    const params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<PagedResponse<Project>>(this.apiUrl, { params });
  }

  /** Obtiene un proyecto por ID */
  getById(id: string): Observable<Project> {
    return this.http.get<Project>(`${this.apiUrl}/${id}`);
  }

  /** Crea un nuevo proyecto */
  create(dto: CreateProjectRequest): Observable<Project> {
    return this.http.post<Project>(this.apiUrl, dto);
  }

  /** Actualiza un proyecto */
  update(id: string, dto: UpdateProjectRequest): Observable<Project> {
    return this.http.put<Project>(`${this.apiUrl}/${id}`, dto);
  }

  /** Soft delete */
  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
