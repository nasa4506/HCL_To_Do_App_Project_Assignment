import { Component, OnInit } from '@angular/core';
import { TaskService } from '../../services/task.service';
import { Task, TaskStats } from '../../models/task.model';

@Component({
  selector: 'app-task-list',
  templateUrl: './task-list.component.html',
  styleUrls: ['./task-list.component.css']
})
export class TaskListComponent implements OnInit {
  tasks: Task[] = [];
  stats: TaskStats = { total: 0, completed: 0, pending: 0 };
  errorMessage = '';
  searchQuery = '';
  activeFilter = 'all';
  isLoading = true;

  readonly priorityLabels = ['Low', 'Medium', 'High'];
  readonly priorityColors = ['#10b981', '#f59e0b', '#f43f5e'];

  constructor(private taskService: TaskService) {}

  ngOnInit(): void {
    this.loadTasks();
    this.loadStats();
  }

  loadTasks(): void {
    this.isLoading = true;
    this.taskService.getTasks().subscribe({
      next: (data) => {
        this.tasks = data;
        this.isLoading = false;
      },
      error: (err) => {
        this.errorMessage = 'Failed to load tasks. Ensure the backend API is running on https://localhost:7137';
        this.isLoading = false;
        console.error(err);
      }
    });
  }

  loadStats(): void {
    this.taskService.getStats().subscribe({
      next: (data) => { this.stats = data; },
      error: (err) => { console.error(err); }
    });
  }

  filterTasks(filter: string): void {
    this.activeFilter = filter;
    this.searchQuery = '';
    this.isLoading = true;

    let observable;
    switch (filter) {
      case 'completed':
        observable = this.taskService.getCompletedTasks();
        break;
      case 'pending':
        observable = this.taskService.getPendingTasks();
        break;
      case 'high':
        observable = this.taskService.getTasksByPriority(2);
        break;
      case 'medium':
        observable = this.taskService.getTasksByPriority(1);
        break;
      case 'low':
        observable = this.taskService.getTasksByPriority(0);
        break;
      default:
        observable = this.taskService.getTasks();
    }

    observable.subscribe({
      next: (data) => { this.tasks = data; this.isLoading = false; },
      error: (err) => { console.error(err); this.isLoading = false; }
    });
  }

  searchTasks(): void {
    if (!this.searchQuery.trim()) {
      this.filterTasks(this.activeFilter === 'all' ? 'all' : this.activeFilter);
      return;
    }
    this.isLoading = true;
    this.taskService.searchTasks(this.searchQuery).subscribe({
      next: (data) => { this.tasks = data; this.isLoading = false; },
      error: (err) => { console.error(err); this.isLoading = false; }
    });
  }

  toggleCompletion(task: Task): void {
    this.taskService.toggleTask(task.id).subscribe({
      next: (res) => {
        task.isCompleted = res.isCompleted;
        this.loadStats();
      },
      error: (err) => { console.error(err); }
    });
  }

  deleteTask(id: number): void {
    if (confirm('Are you sure you want to delete this task?')) {
      this.taskService.deleteTask(id).subscribe({
        next: () => {
          this.tasks = this.tasks.filter(t => t.id !== id);
          this.loadStats();
        },
        error: (err) => { console.error(err); }
      });
    }
  }

  getPriorityLabel(p: number): string {
    return this.priorityLabels[p] || 'Medium';
  }

  getPriorityColor(p: number): string {
    return this.priorityColors[p] || '#f59e0b';
  }

  isOverdue(task: Task): boolean {
    if (!task.dueDate || task.isCompleted) return false;
    return new Date(task.dueDate) < new Date();
  }

  getDaysUntilDue(task: Task): string {
    if (!task.dueDate) return '';
    const now = new Date();
    const due = new Date(task.dueDate);
    const diff = Math.ceil((due.getTime() - now.getTime()) / (1000 * 60 * 60 * 24));
    if (diff < 0) return `${Math.abs(diff)}d overdue`;
    if (diff === 0) return 'Due today';
    if (diff === 1) return 'Due tomorrow';
    return `${diff}d left`;
  }
}
