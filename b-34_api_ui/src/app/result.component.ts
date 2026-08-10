import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-result',
  standalone: true,
  template: `<div class="result-box"><div class="eyebrow">API RESPONSE</div><pre>{{ pretty(value) }}</pre></div>`
})
export class ResultComponent {
  @Input() value: unknown = '';

  pretty(value: unknown) {
    return typeof value === 'string' ? value : JSON.stringify(value, null, 2);
  }
}
