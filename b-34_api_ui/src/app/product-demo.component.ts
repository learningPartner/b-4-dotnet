import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-product-demo',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './product-demo.component.html'
})
export class ProductDemoComponent {
  private readonly api = inject(ApiService);

  productId = 1;
  product: any = { ProdName: '', ProdCategory: '', IsProdActive: true, ProdPrcice: 0 };
  private readonly resultState = signal('No request yet.');
  get result() { return this.resultState(); }

  load(): void {
    this.sendRequest('GET', '/Product/GetAllProducts');
  }

  create(): void {
    this.sendRequest('POST', '/Product/CreateNewProduct', this.product);
  }

  update(): void {
    this.sendRequest('PUT', `/Product/UpdateProduct?id=${this.productId}`, this.product);
  }

  remove(): void {
    this.sendRequest('DELETE', `/Product/DeleteProductById?id=${this.productId}`);
  }

  private sendRequest(method: string, path: string, body?: unknown): void {
    this.api.request(method, path, body).subscribe({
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
