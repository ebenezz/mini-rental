import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';

@Component({
  selector: 'app-inquiry-detail-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule, MatIconModule, MatDividerModule],
  template: `
    <h2 mat-dialog-title class="m-0 font-bold p-4 pb-0">Inquiry Details</h2>
    <mat-dialog-content class="p-4 pt-3">
      <div class="d-flex flex-column gap-3">
        <div class="glass-card p-3">
          <div class="text-muted text-small mb-1">Status</div>
          <span class="badge" [ngClass]="{
            'badge-info': data.status === 'New',
            'badge-warning': data.status === 'Contacted',
            'badge-success': data.status === 'Converted',
            'badge-danger': data.status === 'Rejected'
          }">{{ data.status }}</span>
        </div>

        <div class="glass-card p-3">
          <div class="text-muted text-small mb-1">Contact Information</div>
          <div class="font-semibold text-large">{{ data.name }}</div>
          <div class="d-flex align-center gap-2 mt-1">
            <mat-icon class="text-small" style="font-size: 16px; width: 16px; height: 16px;">email</mat-icon>
            <span>{{ data.email }}</span>
          </div>
          <div class="d-flex align-center gap-2">
            <mat-icon class="text-small" style="font-size: 16px; width: 16px; height: 16px;">phone</mat-icon>
            <span>{{ data.phone }}</span>
          </div>
        </div>

        <div class="glass-card p-3" *ngIf="data.propertyId">
          <div class="text-muted text-small mb-1">Interested In</div>
          <div class="font-semibold">{{ data.propertyTitle }}</div>
          <div class="text-small text-muted">{{ data.propertyAddress }}</div>
        </div>

        <div class="glass-card p-3">
          <div class="text-muted text-small mb-1">Message</div>
          <p class="m-0 text-small whitespace-pre-wrap">{{ data.message }}</p>
        </div>

        <div class="glass-card p-3 border-accent" *ngIf="data.response">
          <div class="font-bold text-small mb-1 text-accent">Agent Response</div>
          <p class="m-0 text-small whitespace-pre-wrap">{{ data.response }}</p>
        </div>

        <div class="text-muted text-tiny text-right">
          Submitted on {{ data.createdAt | date:'medium' }}
        </div>
      </div>
    </mat-dialog-content>
    <mat-dialog-actions align="end" class="p-4 pt-0">
      <button mat-button mat-dialog-close>Close</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .text-large { font-size: 1.25rem; }
    .text-tiny { font-size: 0.7rem; }
    .whitespace-pre-wrap { white-space: pre-wrap; }
  `]
})
export class InquiryDetailDialogComponent {
  constructor(@Inject(MAT_DIALOG_DATA) public data: any) {}
}

