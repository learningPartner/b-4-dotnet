import { CanActivateFn, Router } from '@angular/router';
import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Subscription, tap, timer } from 'rxjs';
import { environment } from '../../environments/environment';

const ACCESS_TOKEN_KEY = 'b34_access_token';
const REFRESH_TOKEN_KEY = 'b34_refresh_token';
const TOKEN_LIFETIME_MS = 2 * 60 * 1000;
const WARNING_BEFORE_EXPIRY_MS = 30 * 1000;

@Injectable({ providedIn: 'root' })
export class AuthService {
    private readonly http = inject(HttpClient);
    readonly showExpiryWarning = signal(false);
    readonly isLoggedIn = signal(Boolean(this.getAccessToken()));
    private expiryTimer?: Subscription;

    constructor() {
        this.startTokenExpiryTimer();
    }

    login(loginDetails: unknown) {
        debugger;
        return this.http.post(`${environment.apiUrl}/UserAuth/login`, loginDetails).pipe(
            tap((loginResponse: any) => this.saveLoginTokens(loginResponse.token, loginResponse.refreshToken))
        );
    }

    refreshAccessToken() {
        return this.http.post(`${environment.apiUrl}/UserAuth/refresh`, {
            refreshToken: this.getRefreshToken()
        }).pipe(
            tap((response: any) => this.saveLoginTokens(response.accessToken, response.refreshToken))
        );
    }

    getAccessToken() {
        return localStorage.getItem(ACCESS_TOKEN_KEY);
    }

    getRefreshToken() {
        return localStorage.getItem(REFRESH_TOKEN_KEY) ?? '';
    }

    saveLoginTokens(accessToken: string, refreshToken: string) {
        debugger;
        localStorage.setItem(ACCESS_TOKEN_KEY, accessToken);
        localStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
        this.isLoggedIn.set(true);
        this.startTokenExpiryTimer();
    }

    clearLogin() {
        localStorage.removeItem(ACCESS_TOKEN_KEY);
        localStorage.removeItem(REFRESH_TOKEN_KEY);
        this.isLoggedIn.set(false);
        this.showExpiryWarning.set(false);
        this.stopTokenExpiryTimer();
    }

    extendSession() {
        this.refreshAccessToken().subscribe({ error: () => this.clearLogin() });
    }

    dismissExpiryWarning() {
        this.showExpiryWarning.set(false);
    }

    private startTokenExpiryTimer() {
        this.stopTokenExpiryTimer();

        const tokenExpiryTime = this.decodeTokenExpiryTime();
        const expiryTime = tokenExpiryTime ?? Date.now() + TOKEN_LIFETIME_MS;
        const timeUntilWarning = Math.max(expiryTime - Date.now() - WARNING_BEFORE_EXPIRY_MS, 0);

        this.expiryTimer = timer(timeUntilWarning).subscribe(() => {
            debugger;
            this.showExpiryWarning.set(true);
        });
    }

    private stopTokenExpiryTimer() {
        this.expiryTimer?.unsubscribe();
        this.expiryTimer = undefined;
    }

    private decodeTokenExpiryTime() {
        const accessToken = this.getAccessToken();
        if (!accessToken) return null;

        try {
            const tokenBody = JSON.parse(atob(accessToken.split('.')[1]));
            return tokenBody.exp * 1000;
        } catch {
            return null;
        }
    }
}

export const authGuard: CanActivateFn = () => {
    const auth = inject(AuthService);
    const router = inject(Router);
    return auth.getAccessToken() ? true : router.createUrlTree(['/login']);
};