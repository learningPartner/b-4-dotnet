import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  constructor(public auth: AuthService) { }
  logout() { this.auth.clearLogin(); }
  extendSession() { this.auth.extendSession(); }
  dismissWarning() { this.auth.dismissExpiryWarning(); }
}
