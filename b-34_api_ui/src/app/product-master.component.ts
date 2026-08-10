import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

interface Product {
  prodId: number;
  catId: number;
  prodName: string;
  prodPrice: string;
  prodImage: string;
  prodDesc: string;
}

const emptyProduct = (): Product => ({
  prodId: 0,
  catId: 0,
  prodName: '',
  prodPrice: '',
  prodImage: '',
  prodDesc: ''
});

@Component({
  selector: 'app-product-master',
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="screen-heading">
      <div><div class="eyebrow">PRODUCT MASTER</div><h1>Products</h1><p>Manage the products stored by the ProductMasterController.</p></div>
      <button class="btn btn-primary" (click)="startNew()">+ Add product</button>
    </div>

    @if (message()) { <div class="alert" [class.alert-success]="success()" [class.alert-danger]="!success()">{{ message() }}</div> }

    <div class="product-layout">
      <section class="product-form-panel">
        <div class="panel-heading"><div><div class="eyebrow">{{ editing ? 'EDIT PRODUCT' : 'NEW PRODUCT' }}</div><h2>{{ editing ? 'Update product' : 'Create product' }}</h2></div>@if (editing) {<button class="btn btn-sm btn-link" (click)="startNew()">Cancel</button>}</div>
        <form (ngSubmit)="saveProduct()">
          <label class="form-label">Product name</label><input class="form-control" name="prodName" required maxlength="50" [(ngModel)]="product.prodName" placeholder="Example: Wireless keyboard">
          <div class="form-row"><div><label class="form-label">Category id</label><input class="form-control" name="catId" required type="number" [(ngModel)]="product.catId"></div><div><label class="form-label">Price</label><input class="form-control" name="prodPrice" maxlength="10" [(ngModel)]="product.prodPrice" placeholder="499.00"></div></div>
          <label class="form-label">Image URL</label><input class="form-control" name="prodImage" maxlength="20" [(ngModel)]="product.prodImage" placeholder="https://...">
          <label class="form-label">Description</label><textarea class="form-control" name="prodDesc" rows="4" maxlength="1000" [(ngModel)]="product.prodDesc" placeholder="Short product description"></textarea>
          <button class="btn btn-primary w-100 mt-3" [disabled]="saving()">{{ saving() ? 'Saving...' : editing ? 'Update product' : 'Create product' }}</button>
        </form>
      </section>

      <section class="product-list-panel">
        <div class="panel-heading"><div><div class="eyebrow">PRODUCT CATALOG</div><h2>All products <span class="count">{{ products().length }}</span></h2></div><button class="btn btn-sm btn-outline-dark" (click)="loadProducts()">Refresh</button></div>
        @if (loading()) { <div class="empty-state">Loading products...</div> } @else if (!products().length) { <div class="empty-state">No products found. Create the first product.</div> } @else {
          <div class="table-responsive"><table class="table product-table"><thead><tr><th>Product</th><th>Category</th><th>Price</th><th>Description</th><th></th></tr></thead><tbody>@for (item of products(); track item.prodId) {<tr><td><strong>{{ item.prodName }}</strong><small>ID: {{ item.prodId }}</small></td><td><span class="category-chip">CAT {{ item.catId }}</span></td><td>{{ item.prodPrice || '-' }}</td><td>{{ item.prodDesc || 'No description' }}</td><td class="actions"><button class="icon-button" title="Edit product" (click)="editProduct(item)">Edit</button><button class="icon-button danger" title="Delete product" (click)="deleteProduct(item)">Delete</button></td></tr>}</tbody></table></div>
        }
      </section>
    </div>
  `
})
export class ProductMasterComponent {
  private readonly api = inject(ApiService);
  products = signal<Product[]>([]);
  product = emptyProduct();
  editing = false;
  loading = signal(false);
  saving = signal(false);
  message = signal('');
  success = signal(false);

  constructor() {
    this.loadProducts();
  }

  loadProducts() {
    this.setLoading(true);

    this.api.request('GET', '/ProductMaster/GetProducts').subscribe({
      next: data => {
        this.products.set(data as Product[]);
        this.setLoading(false);
      },
      error: (error) => this.showError(error)
    });
  }

  saveProduct(): void {
    this.setSaving(true);

    const request = this.editing
      ? this.api.request('PUT', `/ProductMaster/updateProduct?id=${this.product.prodId}`, this.product)
      : this.api.request('POST', '/ProductMaster/CreateNewProduct', this.product);

    request.subscribe({
      next: () => {
        const message = this.editing ? 'Product updated.' : 'Product created.';
        this.showSuccess(message);
        this.startNew();
        this.loadProducts();
        this.setSaving(false);
      },
      error: (error) => this.showError(error)
    });
  }

  editProduct(item: Product): void {
    this.product = { ...item };
    this.editing = true;
    this.message.set('');
  }

  deleteProduct(item: Product): void {
    if (!window.confirm(`Delete ${item.prodName}?`)) {
      return;
    }

    this.api.request('DELETE', `/ProductMaster/DeleteProductById?id=${item.prodId}`).subscribe({
      next: () => {
        this.showSuccess('Product deleted.');
        this.loadProducts();
      },
      error: (error) => this.showError(error)
    });
  }

  startNew(): void {
    this.product = emptyProduct();
    this.editing = false;
  }

  private setLoading(isLoading: boolean): void {
    this.loading.set(isLoading);
  }

  private setSaving(isSaving: boolean): void {
    this.saving.set(isSaving);
  }

  private showSuccess(message: string): void {
    this.message.set(message);
    this.success.set(true);
  }

  private showError(error: any): void {
    const errorMessage = error.error?.message || error.error || 'The API request failed.';

    this.message.set(errorMessage);
    this.success.set(false);
    this.setLoading(false);
    this.setSaving(false);
  }
}
