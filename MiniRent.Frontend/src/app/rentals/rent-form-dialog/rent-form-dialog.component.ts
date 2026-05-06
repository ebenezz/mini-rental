import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatSelectModule } from '@angular/material/select';
import { ApiService } from '../../shared/services/api.service';

@Component({
  selector: 'app-rent-form-dialog',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatDialogModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule,
    MatIconModule, MatProgressSpinnerModule
  ],
  template: `
    <div class="p-4">
      <h2 mat-dialog-title class="m-0 font-bold">Rent Property</h2>
      <mat-dialog-content class="mt-3">
        <p class="text-muted mb-4">You are about to rent <strong>{{ data.propertyTitle }}</strong>.</p>
        
        <form [formGroup]="form" class="d-flex flex-column gap-3">
          <div class="glass-card p-3 mb-3 bg-light">
            <div class="d-flex justify-between mb-2">
              <span class="text-muted">Monthly Rent</span>
              <span class="font-bold">{{ data.monthlyRent | currency }}</span>
            </div>
            <div class="d-flex justify-between">
              <span class="text-muted">Required Deposit</span>
              <span class="font-bold">{{ data.monthlyRent * 1.5 | currency }}</span>
            </div>
          </div>

          <div class="d-flex gap-1">
            <mat-form-field appearance="outline" style="width: 100px;">
              <mat-select formControlName="countryCode">
                <mat-option value="+251">+251</mat-option>
                <mat-option value="+1">+1</mat-option>
                <mat-option value="+44">+44</mat-option>
              </mat-select>
            </mat-form-field>
            <mat-form-field appearance="outline" class="flex-1">
              <mat-label>Phone (9 digits)</mat-label>
              <input matInput formControlName="phoneNumber" placeholder="911223344" maxlength="9">
              <mat-error *ngIf="form.get('phoneNumber')?.hasError('required')">Phone is required</mat-error>
              <mat-error *ngIf="form.get('phoneNumber')?.hasError('pattern')">Must be 9 digits</mat-error>
            </mat-form-field>
          </div>
        </form>
      </mat-dialog-content>

      <mat-dialog-actions align="end" class="mt-4 gap-2">
        <button mat-button (click)="dialogRef.close()">Cancel</button>
        <button mat-raised-button color="primary" 
                [disabled]="form.invalid || loading" 
                (click)="submit()">
          <mat-icon *ngIf="!loading">check</mat-icon>
          <mat-spinner diameter="20" *ngIf="loading" class="mr-2"></mat-spinner>
          Confirm Rent
        </button>
      </mat-dialog-actions>
    </div>
  `,
  styles: [`
    .bg-light { background: #dbd0c2; }
    .min-w-100 { min-width: 100px; }
  `]
})
export class RentFormDialogComponent {
  form: FormGroup;
  loading = false;

  constructor(
    public dialogRef: MatDialogRef<RentFormDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private fb: FormBuilder,
    private api: ApiService,
    private snackBar: MatSnackBar
  ) {
    this.form = this.fb.group({
      countryCode: ['+251', Validators.required],
      phoneNumber: ['', [Validators.required, Validators.pattern(/^\d{9}$/)]],
      propertyId: [data.propertyId],
      monthlyRent: [data.monthlyRent],
      deposit: [data.monthlyRent * 1.5]
    });
  }

  submit() {
    if (this.form.invalid) return;
    this.loading = true;
    const val = this.form.value;
    
    // For tenants, we use a specific endpoint and payload
    const payload = {
      propertyId: val.propertyId,
      phone: `${val.countryCode}${val.phoneNumber}`,
      deposit: val.deposit,
      monthlyRent: val.monthlyRent
    };
    
    this.api.post('/rentals/rent', payload).subscribe({
      next: () => {
        this.snackBar.open('Rental request submitted for approval!', 'Close', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: (err) => {
        console.error('Rental error:', err);
        this.snackBar.open(err.error?.message || 'Failed to submit rental request', 'Close', { duration: 5000 });
        this.loading = false;
      }
    });
  }
}
