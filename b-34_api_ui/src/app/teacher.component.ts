import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-teacher',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './teacher.component.html'
})
export class TeacherComponent {
  private readonly api = inject(ApiService);

  private readonly teachersState = signal<any[]>([]);
  get teachers() { return this.teachersState(); }

  teacher: any = {};

  constructor() {
    this.load();
  }

  load(): void {
    this.api.request('GET', '/Teacher/GetAllTeachers').subscribe({
      next: data => this.teachersState.set(data as any[])
    });
  }

  create(): void {
    this.api.request('POST', '/Teacher/CreateTeahcer', this.teacher).subscribe({
      next: () => {
        this.teacher = {};
        this.load();
      }
    });
  }
}
