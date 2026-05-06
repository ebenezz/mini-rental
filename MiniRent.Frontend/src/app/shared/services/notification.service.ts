import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, tap, interval, switchMap, startWith } from 'rxjs';
import { ApiService } from './api.service';

export interface Notification {
  id: string;
  title: string;
  message: string;
  type: string;
  isRead: boolean;
  relatedEntityId?: string;
  relatedEntityType?: string;
  createdAt: string;
}

import { AuthService } from './auth.service';
import { of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private notificationsSubject = new BehaviorSubject<Notification[]>([]);
  public notifications$ = this.notificationsSubject.asObservable();

  private unreadCountSubject = new BehaviorSubject<number>(0);
  public unreadCount$ = this.unreadCountSubject.asObservable();

  constructor(private api: ApiService, private auth: AuthService) {
    // Poll for notifications every 30 seconds only if authenticated
    this.auth.currentUser$.pipe(
      switchMap(user => {
        if (!user) {
          this.notificationsSubject.next([]);
          this.unreadCountSubject.next(0);
          return of(0);
        }
        return interval(30000).pipe(
          startWith(0),
          switchMap(() => this.getUnreadCount())
        );
      })
    ).subscribe(count => {
      if (typeof count === 'number') this.unreadCountSubject.next(count);
    });

    // Initial load when user changes
    this.auth.currentUser$.subscribe(user => {
      if (user) this.loadNotifications();
    });
  }

  loadNotifications(): void {
    if (!this.auth.isAuthenticated()) return;
    this.api.get<Notification[]>('/notifications').subscribe(notifs => {
      this.notificationsSubject.next(notifs);
    });
  }

  getUnreadCount(): Observable<number> {
    return this.api.get<{count: number}>('/notifications/unread-count').pipe(
      tap(res => this.unreadCountSubject.next(res.count)),
      switchMap(res => [res.count])
    );
  }

  markAsRead(id: string): Observable<void> {
    return this.api.post<void>(`/notifications/${id}/read`).pipe(
      tap(() => {
        const current = this.notificationsSubject.value;
        const updated = current.map(n => n.id === id ? { ...n, isRead: true } : n);
        this.notificationsSubject.next(updated);
        this.unreadCountSubject.next(Math.max(0, this.unreadCountSubject.value - 1));
      })
    );
  }

  markAllAsRead(): Observable<void> {
    return this.api.post<void>('/notifications/read-all').pipe(
      tap(() => {
        const current = this.notificationsSubject.value;
        const updated = current.map(n => ({ ...n, isRead: true }));
        this.notificationsSubject.next(updated);
        this.unreadCountSubject.next(0);
      })
    );
  }
}
