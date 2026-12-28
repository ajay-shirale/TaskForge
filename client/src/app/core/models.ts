export type TaskItemStatus = 'Todo' | 'InProgress' | 'Review' | 'Done';
export type TaskPriority = 'Low' | 'Medium' | 'High' | 'Critical';

export interface User { id: number; fullName: string; email: string; role: string; }
export interface AuthResponse { token: string; expiresAtUtc: string; user: User; }

export interface Project {
  id: number; name: string; description: string; color: string;
  totalTasks: number; doneTasks: number; completionPercent: number; createdAtUtc: string;
}

export interface TaskItem {
  id: number; projectId: number; title: string; description: string;
  status: TaskItemStatus; priority: TaskPriority; dueDateUtc: string | null;
  isOverdue: boolean; createdAtUtc: string; completedAtUtc: string | null;
}

export interface PagedResult<T> {
  items: T[]; page: number; pageSize: number; totalCount: number; totalPages: number;
}

export interface Dashboard {
  totalProjects: number; totalTasks: number; doneTasks: number; overdueTasks: number;
  completionPercent: number; tasksByStatus: Record<string, number>; upcomingTasks: TaskItem[];
}
