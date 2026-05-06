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
import { MatDividerModule } from '@angular/material/divider';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';

import { ApiService } from '../../shared/services/api.service';
import { AuthService } from '../../shared/services/auth.service';
import { InquiryFormDialogComponent } from '../inquiry-form-dialog/inquiry-form-dialog.component';
import { InquiryDetailDialogComponent } from '../inquiry-detail-dialog/inquiry-detail-dialog.component';
import { InquiryResponseDialogComponent } from '../inquiry-response-dialog/inquiry-response-dialog.component';

@Component({
  selector: 'app-inquiry-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatTableModule, MatPaginatorModule,
    MatButtonModule, MatIconModule, MatInputModule, MatSelectModule,
    MatProgressSpinnerModule, MatMenuModule, MatDividerModule, MatDialogModule
  ],
  templateUrl: './inquiry-list.component.html',
  styleUrl: './inquiry-list.component.scss'
})
export class InquiryListComponent implements OnInit {
  displayedColumns: string[] = ['date', 'contact', 'property', 'status', 'actions'];
  dataSource: any[] = [];
  totalCount = 0;
  loading = true;

  filters = {
    page: 1,
    pageSize: 10,
    status: '',
    search: '',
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
    this.loadInquiries();
    this.loadProperties();
  }

  loadProperties() {
    this.api.get<any>('/properties', { pageSize: 100 }).subscribe(res => {
      this.properties = res.items;
    });
  }

  loadInquiries() {
    this.loading = true;

    // Adjust displayed columns for tenants
    if (this.auth.isTenant()) {
      this.displayedColumns = ['date', 'property', 'status', 'actions'];
    } else {
      this.displayedColumns = ['date', 'contact', 'property', 'status', 'actions'];
    }

    // Use search endpoint if search query exists
    if (this.filters.search) {
       this.api.get<any[]>(`/inquiries/search?q=${this.filters.search}`).subscribe({
        next: (res) => {
          this.dataSource = res;
          this.totalCount = res.length;
          this.loading = false;
        },
        error: () => this.loading = false
      });
    } else {
      this.api.get<any>('/inquiries', this.filters).subscribe({
        next: (res) => {
          this.dataSource = res.items;
          this.totalCount = res.totalCount;
          this.loading = false;
        },
        error: () => this.loading = false
      });
    }
  }

  onPageChange(event: PageEvent) {
    this.filters.page = event.pageIndex + 1;
    this.filters.pageSize = event.pageSize;
    this.loadInquiries();
  }

  resetFilters() {
    this.filters.status = '';
    this.filters.search = '';
    this.filters.propertyId = null;
    this.filters.fromDate = null;
    this.filters.toDate = null;
    this.filters.page = 1;
    this.loadInquiries();
  }

  viewDetails(inquiry: any) {
    this.dialog.open(InquiryDetailDialogComponent, {
      width: '500px',
      data: inquiry,
      panelClass: 'glass-dialog'
    });
  }

  openDialog() {
    const dialogRef = this.dialog.open(InquiryFormDialogComponent, {
      width: '600px',
      panelClass: 'glass-dialog'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) this.loadInquiries();
    });
  }

  deleteInquiry(id: string) {
    if (confirm('Are you sure you want to delete this inquiry permanently?')) {
      this.api.delete(`/inquiries/${id}`).subscribe(() => {
        this.snackBar.open('Inquiry deleted', 'Close', { duration: 3000 });
        this.loadInquiries();
      });
    }
  }

  changeStatus(id: string, newStatus: string) {
    const dialogRef = this.dialog.open(InquiryResponseDialogComponent, {
      width: '500px',
      data: { status: newStatus },
      panelClass: 'glass-dialog'
    });

    dialogRef.afterClosed().subscribe(response => {
      if (response === undefined) return; // User cancelled the dialog

      this.api.patch(`/inquiries/${id}/status`, { status: newStatus, response: response }).subscribe(() => {
        this.snackBar.open('Status updated', 'Close', { duration: 3000 });
        this.loadInquiries();
      });
    });
  }
}

