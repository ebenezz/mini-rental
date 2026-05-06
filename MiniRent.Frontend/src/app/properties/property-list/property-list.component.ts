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
import { MatCardModule } from '@angular/material/card';
import { RouterModule } from '@angular/router';
import { MatTooltipModule } from '@angular/material/tooltip';

import { ApiService } from '../../shared/services/api.service';
import { AuthService } from '../../shared/services/auth.service';
import { PropertyFormDialogComponent } from '../property-form-dialog/property-form-dialog.component';

@Component({
  selector: 'app-property-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule, MatTableModule, MatPaginatorModule,
    MatButtonModule, MatIconModule, MatInputModule, MatSelectModule,
    MatProgressSpinnerModule, MatMenuModule, MatDividerModule, MatDialogModule,
    MatCardModule, RouterModule, MatTooltipModule
  ],
  templateUrl: './property-list.component.html',
  styleUrl: './property-list.component.scss'
})
export class PropertyListComponent implements OnInit {
  displayedColumns: string[] = ['title', 'rent', 'beds', 'status', 'actions'];
  dataSource: any[] = [];
  totalCount = 0;
  loading = true;

  filters = {
    page: 1,
    pageSize: 10,
    status: '',
    addressSearch: '',
    bedrooms: null as number | null,
    minRent: null as number | null,
    maxRent: null as number | null,
    sortBy: 'rent_asc'
  };

  constructor(
    private api: ApiService,
    public auth: AuthService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadProperties();
  }

  loadProperties() {
    this.loading = true;
    this.api.get<any>('/properties', this.filters).subscribe({
      next: (res) => {
        this.dataSource = res.items;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  onPageChange(event: PageEvent) {
    this.filters.page = event.pageIndex + 1;
    this.filters.pageSize = event.pageSize;
    this.loadProperties();
  }

  resetFilters() {
    this.filters.status = '';
    this.filters.addressSearch = '';
    this.filters.bedrooms = null;
    this.filters.minRent = null;
    this.filters.maxRent = null;
    this.filters.sortBy = 'rent_asc';
    this.filters.page = 1;
    this.loadProperties();
  }

  openDialog(id?: string) {
    const dialogRef = this.dialog.open(PropertyFormDialogComponent, {
      width: '600px',
      data: { id },
      panelClass: 'glass-dialog'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) this.loadProperties();
    });
  }

  deleteProperty(id: string) {
    if (confirm('Are you sure you want to delete this property?')) {
      this.api.delete(`/properties/${id}`).subscribe(() => {
        this.snackBar.open('Property deleted', 'Close', { duration: 3000 });
        this.loadProperties();
      });
    }
  }

  changeStatus(id: string, newStatus: string) {
    this.api.patch(`/properties/${id}/status`, { status: newStatus }).subscribe(() => {
      this.snackBar.open('Status updated', 'Close', { duration: 3000 });
      this.loadProperties();
    });
  }

  getImageUrl(path: string | null): string {
    if (!path) return 'assets/placeholder-property.jpg';
    return path.startsWith('http') ? path : `http://localhost:5193${path}`;
  }
}

