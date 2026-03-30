export interface Task {
  id: number;
  title: string;
  description?: string;
  isCompleted: boolean;
  priority: number;
  dueDate?: string;
  category?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateTaskDto {
  title: string;
  description?: string;
  priority: number;
  dueDate?: string;
  category?: string;
}

export interface UpdateTaskDto {
  title: string;
  description?: string;
  isCompleted: boolean;
  priority: number;
  dueDate?: string;
  category?: string;
}

export interface TaskStats {
  total: number;
  completed: number;
  pending: number;
}
