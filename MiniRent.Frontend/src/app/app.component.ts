import { Component } from '@angular/core';
import { RouterOutlet, RouterModule } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatBadgeModule } from '@angular/material/badge';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, filter, switchMap } from 'rxjs';
import { ApiService } from './shared/services/api.service';
import { AuthService } from './shared/services/auth.service';
import { NotificationService } from './shared/services/notification.service';
import { UserProfileDialogComponent } from './auth/user-profile-dialog/user-profile-dialog.component';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule, 
    RouterOutlet, 
    RouterModule,
    ReactiveFormsModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule,
    MatMenuModule,
    MatDividerModule,
    MatAutocompleteModule,
    MatFormFieldModule,
    MatInputModule,
    MatSidenavModule,
    MatListModule,
    MatTooltipModule,
    MatDialogModule,
    MatBadgeModule
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  isSidebarVisible = true;
  searchControl = new FormControl('');
  searchResults$ = this.searchControl.valueChanges.pipe(
    debounceTime(300),
    distinctUntilChanged(),
    filter(query => !!query && query.length > 2),
    switchMap(query => this.api.get<any[]>(`/search?q=${query}`))
  );

  constructor(
    public authService: AuthService,
    public notificationService: NotificationService,
    private api: ApiService,
    private router: Router,
    private dialog: MatDialog
  ) {}

  markAsRead(id: string) {
    this.notificationService.markAsRead(id).subscribe();
  }

  markAllAsRead() {
    this.notificationService.markAllAsRead().subscribe();
  }

  openProfileDialog() {
    this.dialog.open(UserProfileDialogComponent, {
      width: '500px',
      autoFocus: false
    });
  }

  toggleSidebar() {
    this.isSidebarVisible = !this.isSidebarVisible;
  }

  onSearchSelect(event: any) {
    const item = event.option.value;
    if (item.type === 'Property') {
      this.router.navigate(['/properties', item.id]);
    } else if (item.type === 'Inquiry') {
      this.router.navigate(['/inquiries']); // No inquiry detail page yet, just go to list
    } else if (item.type === 'Rental') {
      this.router.navigate(['/rentals']);
    }
    this.searchControl.setValue('');
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}

