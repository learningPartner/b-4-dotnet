import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  request(method: string, path: string, body?: unknown) {
    const url = path.startsWith('http') ? path : `${environment.apiUrl}${path.startsWith('/') ? '' : '/'}${path}`;
    const options = body === undefined || body === null || body === '' || body === 'No body' ? {} : { body, headers: new HttpHeaders({ 'Content-Type': 'application/json' }) };
    return this.http.request(method, url, options);
  }
}