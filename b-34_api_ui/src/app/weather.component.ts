import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ApiService } from './services/api.service';

@Component({
  selector: 'app-weather',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './weather.component.html'
})
export class WeatherComponent {
  private readonly api = inject(ApiService);

  private readonly forecastState = signal<any[]>([]);
  get forecast() { return this.forecastState(); }

  constructor() {
    this.load();
  }

  load(): void {
    this.api.request('GET', '/WeatherForecast').subscribe({
      next: data => this.forecastState.set(data as any[])
    });
  }
}
