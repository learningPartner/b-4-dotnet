import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from './services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  template: `
    <main class="login-page"><section class="login-card"><div class="brand-lockup"><span class="brand-mark">B34</span><span>API workspace</span></div><div class="eyebrow">WELCOME BACK</div><h1>Sign in</h1><p>Sign in to manage your product catalog.</p><form (ngSubmit)="login()"><label class="form-label">Email</label><input class="form-control" name="email" type="email" required [(ngModel)]="form.email" placeholder="you@example.com"><label class="form-label">Password</label><input class="form-control" name="password" type="password" required [(ngModel)]="form.password" placeholder="Your password"><button class="btn btn-primary w-100 mt-3" [disabled]="busy()">{{ busy() ? 'Signing in...' : 'Sign in' }}</button></form>@if (error()) {<div class="alert alert-danger mt-3">{{ error() }}</div>}</section><aside class="login-aside"><div class="eyebrow">B34 API APPLICATION</div><h2>Your catalog, in one place.</h2><p>Products, categories, prices, and descriptions stay organized in a simple workspace connected to your ASP.NET Core API.</p></aside></main>
  `
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  form = { email: '', password: '' };
  busy = signal(false);
  error = signal('');

  login() {
    this.busy.set(true);
    this.error.set('');
    this.auth.login(this.form).subscribe({
      next: () => this.router.navigate(['/products']),
      error: (error) => { this.error.set(error.error?.message || 'Email or password is incorrect.'); this.busy.set(false); }
    });
  }
}
