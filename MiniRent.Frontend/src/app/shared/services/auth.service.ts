import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { ApiService } from './api.service';
import { Router } from '@angular/router';

export interface UserProfile {
  id: string;
  username: string;
  fullName: string;
  role: 'Admin' | 'Agent' | 'Tenant';
  createdAt: string;
  email?: string;
  phone?: string;
}

export interface AuthResponse {
  token: string;
  username: string;
  fullName: string;
  role: 'Admin' | 'Agent' | 'Tenant';
  expiresAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject = new BehaviorSubject<UserProfile | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private api: ApiService, private router: Router) {
    this.loadUserFromStorage();
  }

  public get currentUserValue(): UserProfile | null {
    return this.currentUserSubject.value;
  }

  public get token(): string | null {
    return localStorage.getItem('minirent_token');
  }

  login(credentials: any): Observable<AuthResponse> {
    return this.api.post<AuthResponse>('/auth/login', credentials).pipe(
      tap(response => {
        localStorage.setItem('minirent_token', response.token);
        const user: UserProfile = {
          id: '', // Not strictly needed in token payload if we don't decode it, but backend returns profile details
          username: response.username,
          fullName: response.fullName,
          role: response.role,
          createdAt: new Date().toISOString()
        };
        localStorage.setItem('minirent_user', JSON.stringify(user));
        this.currentUserSubject.next(user);
      })
    );
  }

  register(userData: any): Observable<UserProfile> {
    return this.api.post<UserProfile>('/auth/register', userData);
  }

  getUsers(): Observable<UserProfile[]> {
    return this.api.get<UserProfile[]>('/auth/users');
  }

  deleteUser(id: string): Observable<void> {
    return this.api.delete<void>(`/auth/users/${id}`);
  }

  getProfile(): Observable<UserProfile> {
    return this.api.get<UserProfile>('/auth/profile').pipe(
      tap(user => {
        localStorage.setItem('minirent_user', JSON.stringify(user));
        this.currentUserSubject.next(user);
      })
    );
  }

  updateProfile(userData: any): Observable<UserProfile> {
    return this.api.put<UserProfile>('/auth/profile', userData).pipe(
      tap(user => {
        localStorage.setItem('minirent_user', JSON.stringify(user));
        this.currentUserSubject.next(user);
      })
    );
  }

  changePassword(passwordData: any): Observable<any> {
    return this.api.post<any>('/auth/change-password', passwordData);
  }

  forgotPassword(data: { usernameOrEmail: string }): Observable<any> {
    return this.api.post<any>('/auth/forgot-password', data);
  }

  resetPassword(data: any): Observable<any> {
    return this.api.post<any>('/auth/reset-password', data);
  }

  logout() {
    localStorage.removeItem('minirent_token');
    localStorage.removeItem('minirent_user');
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  private loadUserFromStorage() {
    const userStr = localStorage.getItem('minirent_user');
    if (userStr) {
      this.currentUserSubject.next(JSON.parse(userStr));
    }
  }

  isAdmin(): boolean {
    return this.currentUserValue?.role === 'Admin';
  }

  isTenant(): boolean {
    return this.currentUserValue?.role === 'Tenant';
  }

  isAuthenticated(): boolean {
    return !!this.token;
  }
}

