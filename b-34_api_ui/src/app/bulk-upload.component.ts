import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-bulk-upload',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './bulk-upload.component.html'
})
export class BulkUploadComponent {
  private readonly api = inject(ApiService);

  json = '[{ "categoryId": 0, "categoryName": "Books", "logo": "book" }]';
  ids = '';

  result = signal('No batch request yet.');
  message = signal('');
  success = signal(false);

  save(): void {
    const categories = this.parseJson();

    if (categories === null) {
      return;
    }

    this.sendRequest('POST', '/BulkUpload/AddBulkCategory', categories);
  }

  load(): void {
    this.sendRequest('GET', '/BulkUpload/getAllCategory');
  }

  deleteMany(): void {
    const categoryIds = this.getCategoryIds();
    this.sendRequest('DELETE', '/BulkUpload/DeleteCategoryMultiple', categoryIds);
  }

  private parseJson(): unknown[] | null {
    try {
      return JSON.parse(this.json) as unknown[];
    } catch {
      this.message.set('Enter valid JSON.');
      this.success.set(false);
      return null;
    }
  }

  private getCategoryIds(): number[] {
    return this.ids
      .split(',')
      .map(id => Number(id.trim()))
      .filter(id => id > 0);
  }

  private sendRequest(method: string, path: string, body?: unknown): void {
    this.api.request(method, path, body).subscribe({
      next: data => this.handleSuccess(data),
      error: error => this.handleError(error)
    });
  }

  private handleSuccess(data: unknown): void {
    this.result.set(JSON.stringify(data, null, 2));
    this.message.set('Request completed.');
    this.success.set(true);
  }

  private handleError(error: any): void {
    const errorDetails = error.error || error.message;

    this.result.set(JSON.stringify(errorDetails, null, 2));
    this.message.set('Request failed.');
    this.success.set(false);
  }
}
