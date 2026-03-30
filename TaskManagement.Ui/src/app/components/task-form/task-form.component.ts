import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TaskService } from '../../services/task.service';
import { Task } from '../../models/task.model';

@Component({
  selector: 'app-task-form',
  templateUrl: './task-form.component.html',
  styleUrls: ['./task-form.component.css']
})
export class TaskFormComponent implements OnInit {
  taskForm: FormGroup;
  isEditMode = false;
  taskId!: number;
  isLoading = false;
  isSaving = false;

  categories = ['Work', 'Personal', 'Shopping', 'Learning', 'Health', 'Finance', 'Other'];

  constructor(
    private fb: FormBuilder,
    private taskService: TaskService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.taskForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      description: [''],
      isCompleted: [false],
      priority: [1],
      dueDate: [''],
      category: ['']
    });
  }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEditMode = true;
      this.taskId = +idParam;
      this.loadTask(this.taskId);
    }
  }

  loadTask(id: number): void {
    this.isLoading = true;
    this.taskService.getTask(id).subscribe({
      next: (task: Task) => {
        this.taskForm.patchValue({
          title: task.title,
          description: task.description,
          isCompleted: task.isCompleted,
          priority: task.priority,
          dueDate: task.dueDate ? this.formatDateForInput(task.dueDate) : '',
          category: task.category || ''
        });
        this.isLoading = false;
      },
      error: (err) => {
        console.error(err);
        this.isLoading = false;
      }
    });
  }

  onSubmit(): void {
    if (this.taskForm.invalid) return;

    this.isSaving = true;
    const formValue = this.taskForm.value;

    const taskData = {
      ...formValue,
      dueDate: formValue.dueDate || null,
      category: formValue.category || null
    };

    if (this.isEditMode) {
      this.taskService.updateTask(this.taskId, taskData).subscribe({
        next: () => { this.router.navigate(['/tasks']); },
        error: (err) => { console.error(err); this.isSaving = false; }
      });
    } else {
      this.taskService.createTask(taskData).subscribe({
        next: () => { this.router.navigate(['/tasks']); },
        error: (err) => { console.error(err); this.isSaving = false; }
      });
    }
  }

  setPriority(level: number): void {
    this.taskForm.patchValue({ priority: level });
  }

  private formatDateForInput(dateStr: string): string {
    const d = new Date(dateStr);
    return d.toISOString().split('T')[0];
  }
}
