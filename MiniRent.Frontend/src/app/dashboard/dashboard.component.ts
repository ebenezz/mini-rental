import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ApiService } from '../shared/services/api.service';
import { AuthService } from '../shared/services/auth.service';
import { Router } from '@angular/router';

export interface DashboardData {
  totalProperties: number;
  availableProperties: number;
  rentedProperties: number;
  reservedProperties: number;
  maintenanceProperties: number;
  newInquiriesThisMonth: number;
  totalMonthlyRevenue: number;
  totalLifetimeRevenue: number;
  recentActivities: { type: string; description: string; occurredAt: string }[];
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  data: DashboardData | null = null;
  loading = true;
  currentDate = new Date();

  constructor(
    private api: ApiService,
    private auth: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    if (this.auth.isTenant()) {
      this.router.navigate(['/tenant-dashboard']);
      return;
    }

    this.api.get<DashboardData>('/dashboard').subscribe({
      next: (res) => {
        this.data = res;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }
}

