import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-employee-master',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './employee-master.component.html'
})
export class EmployeeMasterComponent {
  private readonly api = inject(ApiService);

  private readonly employeesState = signal<any[]>([]);
  get employees() { return this.employeesState(); }

  employee: any = {};

  constructor() {
    this.load();
  }

  load(): void {
    this.api.request('GET', '/EmployeeMaster/getAllEmployee').subscribe({
      next: data => this.employeesState.set(data as any[])
    });
  }

  create(): void {
    this.api.request('POST', '/EmployeeMaster/CreateNewEmployee', this.employee).subscribe({
      next: () => {
        this.employee = {};
        this.load();
      }
    });
  }

  remove(id: number): void {
    if (!confirm('Delete this employee?')) {
      return;
    }

    this.api.request('DELETE', `/EmployeeMaster/DeleteEmployee?id=${id}`).subscribe({
      next: () => this.load()
    });
  }
}
