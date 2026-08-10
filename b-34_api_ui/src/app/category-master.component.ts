import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-category-master',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './category-master.component.html'
})
export class CategoryMasterComponent {
  private readonly api = inject(ApiService);

  categories = signal<any[]>([]);
  category = { categoryId: 0, categoryName: '', logo: '' };
  editing = false;
  message = signal('');
  success = signal(false);

  constructor() {
    this.load();
  }

  load(): void {
    this.api.request('GET', '/CategoryMaster').subscribe({
      next: data => this.categories.set(data as any[]),
      error: error => this.showError(error)
    });
  }

  save() {
    const request = this.editing
      ? this.api.request('PUT', `/CategoryMaster/${this.category.categoryId}`, this.category)
      : this.api.request('POST', '/CategoryMaster', this.category);

    request.subscribe({
      next: () => {
        this.message.set(this.editing ? 'Category updated.' : 'Category created.');
        this.success.set(true);
        this.newCategory();
        this.load();
      },
      error: error => this.showError(error)
    });
  }

  edit(item: any): void {
    this.category = { ...item };
    this.editing = true;
  }

  newCategory(): void {
    this.category = { categoryId: 0, categoryName: '', logo: '' };
    this.editing = false;
  }

  remove(id: number): void {
    if (!confirm('Delete this category?')) {
      return;
    }

    this.api.request('DELETE', `/CategoryMaster/${id}`).subscribe({
      next: () => this.load(),
      error: error => this.showError(error)
    });
  }

  private showError(error: any): void {
    this.message.set(error.error?.message || error.error || 'Request failed.');
    this.success.set(false);
  }
}
