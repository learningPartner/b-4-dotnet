import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-employee-onboarding',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './employee-onboarding.component.html'
})
export class EmployeeOnboardingComponent {
  private readonly api = inject(ApiService);

  employee: any = { empName: '', empMobile: '', empEmail: '', identity: { panCardNo: '', aadharCardNo: '', drivingLicinenceNo: '' } };
  private readonly employeesState = signal<any[]>([]);
  get employees() { return this.employeesState(); }

  constructor() {
    this.load();
  }

  load(): void {
    this.api.request('GET', '/EmployeeOnboarding/getEmployees').subscribe({
      next: data => this.employeesState.set(data as any[])
    });
  }

  create(): void {
    this.api.request('POST', '/EmployeeOnboarding/CreateNeAddEmpNestedwEmp', this.employee).subscribe({
      next: () => {
        this.load();
        this.clear();
      }
    });
  }

  clear(): void {
    this.employee = {
      empName: '',
      empMobile: '',
      empEmail: '',
      identity: {
        panCardNo: '',
        aadharCardNo: '',
        drivingLicinenceNo: ''
      }
    };
  }

  remove(id: number): void {
    if (!confirm('Delete this employee?')) {
      return;
    }

    this.api.request('GET', `/EmployeeOnboarding/deleteEmployeeById?id=${id}`).subscribe({
      next: () => this.load()
    });
  }
}
