import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';

@Component({
  selector: 'app-rental-detail-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule, MatIconModule, MatDividerModule],
  template: `
    <h2 mat-dialog-title class="m-0 font-bold p-4 pb-0">Rental Details</h2>
    <mat-dialog-content class="p-4 pt-3">
      <div class="d-flex flex-column gap-3">
        <div class="glass-card p-3">
          <div class="text-muted text-small mb-1">Property</div>
          <div class="font-semibold">{{ data.propertyTitle }}</div>
          <div class="text-small text-muted">{{ data.propertyAddress }}</div>
        </div>

        <div class="glass-card p-3">
          <div class="text-muted text-small mb-1">Tenant Information</div>
          <div class="font-semibold">{{ data.tenantName }}</div>
          <div class="text-small">{{ data.tenantPhone }}</div>
        </div>

        <div class="grid-2 gap-3">
          <div class="glass-card p-3">
            <div class="text-muted text-small mb-1">Start Date</div>
            <div class="font-semibold">{{ data.startDate | date:'mediumDate' }}</div>
          </div>
          <div class="glass-card p-3">
            <div class="text-muted text-small mb-1">End Date</div>
            <div class="font-semibold">{{ data.endDate ? (data.endDate | date:'mediumDate') : 'Active' }}</div>
          </div>
        </div>

        <div class="grid-2 gap-3">
          <div class="glass-card p-3">
            <div class="text-muted text-small mb-1">Monthly Rent</div>
            <div class="font-semibold text-success">$ {{ data.monthlyRent | number:'1.2-2' }}</div>
          </div>
          <div class="glass-card p-3">
            <div class="text-muted text-small mb-1">Deposit</div>
            <div class="font-semibold text-accent">$ {{ data.deposit | number:'1.2-2' }}</div>
          </div>
        </div>

        <div *ngIf="!data.isActive" class="glass-card p-3 bg-primary-soft">
          <div class="text-muted text-small mb-1">Total Rent Paid</div>
          <div class="font-bold text-large text-primary">$ {{ data.totalPaid | number:'1.2-2' }}</div>
        </div>

        <div *ngIf="data.notes" class="glass-card p-3">
          <div class="text-muted text-small mb-1">Notes</div>
          <div class="text-small">{{ data.notes }}</div>
        </div>
      </div>
    </mat-dialog-content>
    <mat-dialog-actions align="end" class="p-4 pt-0">
      <button mat-button mat-dialog-close>Close</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .grid-2 { display: grid; grid-template-columns: 1fr 1fr; }
    .bg-primary-soft { background: rgba(157, 128, 98, 0.1); }
    .text-large { font-size: 1.25rem; }
  `]
})
export class RentalDetailDialogComponent {
  constructor(@Inject(MAT_DIALOG_DATA) public data: any) {}
}

