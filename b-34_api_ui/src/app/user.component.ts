import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-user',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './user.component.html'
})
export class UserComponent {
  private readonly api = inject(ApiService);

  private readonly rowsState = signal<any[]>([]);
  get rows() { return this.rowsState(); }

  search = '';

  load(path: string): void {
    this.api.request('GET', path).subscribe({
      next: data => this.rowsState.set(data as any[])
    });
  }

  searchEmployees(): void {
    const searchText = encodeURIComponent(this.search.toLowerCase());
    this.load(`/User/searchEmpByName?searchText=${searchText}`);
  }
}
