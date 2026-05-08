import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatMenuModule } from '@angular/material/menu';
import { ApiService } from '../../shared/services/api.service';
import { AuthService } from '../../shared/services/auth.service';
import { PropertyFormDialogComponent } from '../property-form-dialog/property-form-dialog.component';
import { InquiryFormDialogComponent } from '../../inquiries/inquiry-form-dialog/inquiry-form-dialog.component';
import { RentFormDialogComponent } from '../../rentals/rent-form-dialog/rent-form-dialog.component';
import { FeedbackComponent } from '../feedback/feedback.component';

@Component({
  selector: 'app-property-detail',
  standalone: true,
  imports: [
    CommonModule, 
    RouterModule, 
    MatButtonModule, 
    MatIconModule, 
    MatProgressSpinnerModule, 
    MatDividerModule,
    MatCardModule,
    MatDialogModule,
    MatMenuModule,
    FeedbackComponent
  ],
  templateUrl: './property-detail.component.html',
  styleUrl: './property-detail.component.scss'
})
export class PropertyDetailComponent implements OnInit {
  property: any;
  loading = true;
  canSubmitFeedback = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private api: ApiService,
    public auth: AuthService,
    private snackBar: MatSnackBar,
    private dialog: MatDialog
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.loadProperty(params['id']);
      }
    });
  }

  loadProperty(id: string) {
    this.loading = true;
    this.api.get<any>(`/properties/${id}`).subscribe({
      next: (res) => {
        this.property = res;
        this.loading = false;
        this.checkFeedbackEligibility();
      },
      error: (err) => {
        this.snackBar.open('Error loading property details', 'Close', { duration: 3000 });
        this.loading = false;
        this.router.navigate(['/properties']);
      }
    });
  }

  openEditDialog() {
    const dialogRef = this.dialog.open(PropertyFormDialogComponent, {
      width: '600px',
      data: { id: this.property.id },
      panelClass: 'glass-dialog'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) this.loadProperty(this.property.id);
    });
  }

  addInquiry() {
    if (!this.auth.isAuthenticated()) {
      const snackBarRef = this.snackBar.open('You need to log in to submit an inquiry.', 'Sign In', { 
        duration: 5000,
        panelClass: ['glass-snackbar'] 
      });
      
      snackBarRef.onAction().subscribe(() => {
        this.router.navigate(['/login']);
      });
      return;
    }

    this.dialog.open(InquiryFormDialogComponent, {
      width: '500px',
      data: { propertyId: this.property.id },
      panelClass: 'glass-dialog'
    });
  }

  rentNow() {
    const dialogRef = this.dialog.open(RentFormDialogComponent, {
      width: '450px',
      data: { 
        propertyId: this.property.id, 
        propertyTitle: this.property.title,
        monthlyRent: this.property.monthlyRent
      },
      panelClass: 'glass-dialog'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) this.loadProperty(this.property.id);
    });
  }

  changeStatus(newStatus: string) {
    this.api.patch(`/properties/${this.property.id}/status`, { status: newStatus }).subscribe({
      next: () => {
        this.snackBar.open('Status updated successfully', 'Close', { duration: 3000 });
        this.loadProperty(this.property.id);
      },
      error: (err) => {
        this.snackBar.open(err.error?.message || 'Failed to update status', 'Close', { duration: 5000 });
      }
    });
  }

  deleteProperty() {
    if (confirm('Are you sure you want to delete this property?')) {
      this.api.delete(`/properties/${this.property.id}`).subscribe({
        next: () => {
          this.snackBar.open('Property deleted successfully', 'Close', { duration: 3000 });
          this.router.navigate(['/properties']);
        },
        error: (err) => {
          this.snackBar.open(err.error?.message || 'Failed to delete property', 'Close', { duration: 5000 });
        }
      });
    }
  }

  checkFeedbackEligibility() {
    if (this.auth.isTenant()) {
      // Check if this tenant has a rental record for this property
      this.api.get<any>('/rentals').subscribe(res => {
        const rentals = res.items || [];
        this.canSubmitFeedback = rentals.some((r: any) => r.propertyId === this.property.id);
      });
    }
  }

  getImageUrl(path: string | null): string {
    if (!path) return 'assets/placeholder-property.jpg';
    return path.startsWith('http') ? path : `http://localhost:5193${path}`;
  }
}

