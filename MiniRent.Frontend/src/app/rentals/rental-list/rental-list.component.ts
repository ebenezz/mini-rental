import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatMenuModule } from '@angular/material/menu';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '../../shared/services/auth.service';
import { ApiService } from '../../shared/services/api.service';
import { RentalFormDialogComponent } from '../rental-form-dialog/rental-form-dialog.component';
import { RentalDetailDialogComponent } from '../rental-detail-dialog/rental-detail-dialog.component';

@Component({
  selector: 'app-rental-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatTableModule, MatPaginatorModule,
    MatButtonModule, MatIconModule, MatInputModule, MatSelectModule,
    MatProgressSpinnerModule, MatMenuModule, MatDialogModule
  ],
  templateUrl: './rental-list.component.html',
  styleUrl: './rental-list.component.scss' // Create an empty file or share the one from properties if needed
})
export class RentalListComponent implements OnInit { 
  displayedColumns: string[] = ['property', 'tenant', 'dates', 'rent', 'status', 'actions'];
  dataSource: any[] = [];
  totalCount = 0;
  loading = true;

  filters = {
    page: 1,
    pageSize: 10,
    isActive: null as boolean | null,
    propertyId: null as string | null,
    fromDate: null as string | null,
    toDate: null as string | null
  };

  properties: any[] = [];

  constructor(
    private api: ApiService,
    public auth: AuthService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadRentals();
    this.loadProperties();
  }

  loadProperties() {
    this.api.get<any>('/properties', { pageSize: 100 }).subscribe(res => {
      this.properties = res.items;
    });
  }

  loadRentals() {
    this.loading = true;
    const endpoint = '/rentals';
    
    // Adjust displayed columns for tenants
    if (this.auth.isTenant()) {
      this.displayedColumns = ['property', 'dates', 'rent', 'status'];
    } else {
      this.displayedColumns = ['property', 'tenant', 'dates', 'rent', 'status', 'actions'];
    }

    this.api.get<any>(endpoint, this.filters).subscribe({
      next: (res) => {
        // Handle both paged and non-paged results
        if (Array.isArray(res)) {
          this.dataSource = res;
          this.totalCount = res.length;
        } else {
          this.dataSource = res.items;
          this.totalCount = res.totalCount;
        }
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  onPageChange(event: PageEvent) {
    this.filters.page = event.pageIndex + 1;
    this.filters.pageSize = event.pageSize;
    this.loadRentals();
  }

  openDialog(id?: string) {
    const dialogRef = this.dialog.open(RentalFormDialogComponent, {
      width: '600px',
      data: { id },
      panelClass: 'glass-dialog'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) this.loadRentals();
    });
  }

  resetFilters() {
    this.filters.isActive = null;
    this.filters.propertyId = null;
    this.filters.fromDate = null;
    this.filters.toDate = null;
    this.filters.page = 1;
    this.loadRentals();
  }

  viewDetails(rental: any) {
    this.dialog.open(RentalDetailDialogComponent, {
      width: '500px',
      data: rental,
      panelClass: 'glass-dialog'
    });
  }

  endRental(id: string) {
    if (confirm('Are you sure you want to end this rental? The property will become Available again.')) {
      this.api.post(`/rentals/${id}/end`, { endDate: new Date().toISOString() }).subscribe(() => {
        this.snackBar.open('Rental ended successfully', 'Close', { duration: 3000 });
        this.loadRentals();
      });
    }
  }

  approveRental(id: string) {
    if (confirm('Approve this rental application? The property will be marked as Rented.')) {
      this.api.post(`/rentals/${id}/approve`, {}).subscribe({
        next: () => {
          this.snackBar.open('Rental application approved!', 'Close', { duration: 3000 });
          this.loadRentals();
        },
        error: (err) => {
          this.snackBar.open(err.error?.message || 'Failed to approve rental', 'Close', { duration: 5000 });
        }
      });
    }
  }
}

