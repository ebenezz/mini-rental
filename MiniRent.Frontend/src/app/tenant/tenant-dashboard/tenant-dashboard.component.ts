import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { RouterModule } from '@angular/router';
import { ApiService } from '../../shared/services/api.service';
import { AuthService } from '../../shared/services/auth.service';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';

@Component({
  selector: 'app-tenant-dashboard',
  standalone: true,
  imports: [
    CommonModule, MatCardModule, MatTableModule, MatButtonModule, 
    MatIconModule, MatChipsModule, RouterModule, MatProgressSpinnerModule,
    MatDividerModule
  ],
  templateUrl: './tenant-dashboard.component.html',
  styleUrl: './tenant-dashboard.component.scss'
})
export class TenantDashboardComponent implements OnInit {
  myRentals: any[] = [];
  myInquiries: any[] = [];
  loading = true;

  constructor(private api: ApiService, public auth: AuthService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData() {
    this.loading = true;
    this.api.get<any>('/rentals').subscribe({
      next: (res) => {
        this.myRentals = res.items || [];
      },
      error: (err) => console.error('Error loading rentals', err)
    });

    this.api.get<any>('/inquiries').subscribe({
      next: (res) => {
        this.myInquiries = res.items || [];
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading inquiries', err);
        this.loading = false;
      }
    });
  }

  getActiveLease() {
    return this.myRentals.find(r => r.isActive);
  }

  getImageUrl(path: string | null): string {
    if (!path) return 'assets/placeholder-property.jpg';
    return path.startsWith('http') ? path : `http://localhost:5193${path}`;
  }
}

