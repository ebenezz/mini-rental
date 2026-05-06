import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-inquiry-response-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  template: `
    <h2 mat-dialog-title class="m-0 font-bold p-4 pb-0">Update Status & Respond</h2>
    <mat-dialog-content class="p-4 pt-3">
      <div class="text-small text-muted mb-3">
        You are marking this inquiry as <strong>{{ data.status }}</strong>.
      </div>
      
      <mat-form-field appearance="outline" class="w-100">
        <mat-label>Response to Tenant (Optional)</mat-label>
        <textarea matInput [(ngModel)]="response" rows="4" placeholder="Enter your response here..."></textarea>
      </mat-form-field>
    </mat-dialog-content>
    <mat-dialog-actions align="end" class="p-4 pt-0">
      <button mat-button mat-dialog-close>Cancel</button>
      <button mat-raised-button color="primary" (click)="submit()">Submit</button>
    </mat-dialog-actions>
  `,
  styles: [`
    .w-100 { width: 100%; }
  `]
})
export class InquiryResponseDialogComponent {
  response: string = '';

  constructor(
    public dialogRef: MatDialogRef<InquiryResponseDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { status: string }
  ) {}

  submit() {
    this.dialogRef.close(this.response);
  }
}

