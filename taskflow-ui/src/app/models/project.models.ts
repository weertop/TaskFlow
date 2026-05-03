/** Representa un proyecto en el frontend */
export interface Project {
  id: string;
  name: string;
  description: string;
  ownerId: string;
  ownerUsername: string;
  tasksCount: number;
  createdAt: string;
}

/** Datos para crear un proyecto */
export interface CreateProjectRequest {
  name: string;
  description: string;
}

/** Datos para actualizar un proyecto */
export interface UpdateProjectRequest {
  name: string;
  description: string;
}

/** Respuesta paginada generica - reutilizada en tareas y proyectos */
export interface PagedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}
