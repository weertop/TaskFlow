/** Representa una tarea en el frontend */
export interface TaskItem {
  id: string;
  title: string;
  description: string;
  projectId: string;
  projectName: string;
  assignedToId: string | null;
  assignedToUsername: string | null;
  priority: string;
  status: string;
  dueDate: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  projectId: string;
  priority: string;
  dueDate: string | null;
}

export interface UpdateTaskRequest {
  title: string;
  description: string;
  priority: string;
  status: string;
  dueDate: string | null;
  assignedToId: string | null;
}

export interface UpdateTaskStatusRequest {
  newStatus: string;
}

/** Datos agregados del dashboard */
export interface Dashboard {
  totalProjects: number;
  totalTasks: number;
  completedTasks: number;
  pendingTasks: number;
  overdueTasks: number;
  tasksByPriority: { priority: string; count: number }[];
  tasksByStatus: { status: string; count: number }[];
}
