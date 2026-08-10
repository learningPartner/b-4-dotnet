import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-customer',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './customer.component.html'
})
export class CustomerComponent {
  private readonly api = inject(ApiService);

  private readonly customersState = signal<any[]>([]);
  get customers() { return this.customersState(); }

  customer: any = { name: '', email: '', mobile: '', address: [] };
  address: any = {};

  constructor() {
    this.load();
  }

  load(): void {
    this.api.request('GET', '/Customer/GetCustomers').subscribe({
      next: data => this.customersState.set(data as any[])
    });
  }

  addAddress(): void {
    this.customer.address.push({ ...this.address });
    this.address = {};
  }

  save(): void {
    const isEditing = Boolean(this.customer.custId);
    const method = isEditing ? 'PUT' : 'POST';
    const path = isEditing ? '/Customer/UpdateCustomer' : '/Customer/CreateCustomer';

    this.api.request(method, path, this.customer).subscribe({
      next: () => {
        this.newCustomer();
        this.load();
      }
    });
  }

  edit(item: any): void {
    this.api.request('GET', `/Customer/getCustomerById?id=${item.custId}`).subscribe({
      next: data => this.customer = data
    });
  }

  newCustomer(): void {
    this.customer = { name: '', email: '', mobile: '', address: [] };
    this.address = {};
  }

  remove(id: number): void {
    if (!confirm('Delete this customer?')) {
      return;
    }

    this.api.request('GET', `/Customer/DeleteById?id=${id}`).subscribe({
      next: () => this.load()
    });
  }
}
