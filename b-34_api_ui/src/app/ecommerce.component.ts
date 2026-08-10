import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-ecommerce',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './ecommerce.component.html'
})
export class EcommerceComponent {
  private readonly api = inject(ApiService);

  product: any = {};
  private readonly resultState = signal('');
  get result() { return this.resultState(); }

  create(): void {
    this.api.request('POST', '/Ecommerce/CrrateEcomProduct', this.product).subscribe({
      next: data => this.showResult(data),
      error: error => this.showError(error)
    });
  }

  private showResult(data: unknown): void {
    this.resultState.set(JSON.stringify(data, null, 2));
  }

  private showError(error: any): void {
    const errorDetails = error.error || error.message;
    this.resultState.set(JSON.stringify(errorDetails, null, 2));
  }
}
