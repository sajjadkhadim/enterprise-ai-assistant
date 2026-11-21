import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  CurrentUser,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  RegisterResponse
} from './auth.models';

/**
 * @description
 * The `AuthService` provides authentication service that shortens creating instances of
 * `Register`,`Login`, `Logout`, and `Token`. It reduces the amount of boilerplate needed to
 * build complex auth operations.
 *
 * @see [JWT Guide](guide/jwt.io)
 *
 * @publicApi
 */
@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiBaseUrl}/auth`;
  private readonly tokenKey = 'enterprise_ai_access_token';

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(
        `${this.apiUrl}/login`,
        request
      )
      .pipe(
        tap(response => {
          this.setToken(response.accessToken);
        })
      );
  }

  register(
    request: RegisterRequest
  ): Observable<RegisterResponse> {
    return this.http
      .post<RegisterResponse>(
        `${this.apiUrl}/register`,
        request
      )
      .pipe(
        tap(response => {
          this.setToken(response.accessToken);
        })
      );
  }

  getCurrentUser(): Observable<CurrentUser> {
    return this.http.get<CurrentUser>(
      `${this.apiUrl}/me`
    );
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  isAuthenticated(): boolean {
    return this.getToken() !== null;
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
  }

  private setToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
  }
}