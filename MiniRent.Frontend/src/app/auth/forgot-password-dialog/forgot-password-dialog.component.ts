import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../shared/services/auth.service';

@Component({
  selector: 'app-forgot-password-dialog',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  template: `
    <div class="p-4">
      <h2 mat-dialog-title class="m-0 font-bold d-flex align-center gap-2">
        <mat-icon color="primary">lock_reset</mat-icon>
        Password Recovery
      </h2>
      
      <mat-dialog-content class="mt-3">
        <div *ngIf="step === 1">
          <p class="text-muted mb-4">Enter your username or email address and we'll send you a reset token.</p>
          <form [formGroup]="forgotForm" (ngSubmit)="onRequestToken()" class="d-flex flex-column gap-3">
            <mat-form-field appearance="outline">
              <mat-label>Username or Email</mat-label>
              <input matInput formControlName="usernameOrEmail" placeholder="Enter your identity">
              <mat-icon matSuffix>person</mat-icon>
            </mat-form-field>
          </form>
        </div>

        <div *ngIf="step === 2">
          <p class="text-muted mb-4">A reset token has been generated. Please check your console (simulating email) and enter it below.</p>
          <form [formGroup]="resetForm" (ngSubmit)="onResetPassword()" class="d-flex flex-column gap-3">
            <mat-form-field appearance="outline">
              <mat-label>Reset Token (6 digits)</mat-label>
              <input matInput formControlName="resetToken" placeholder="123456">
              <mat-icon matSuffix>vpn_key</mat-icon>
            </mat-form-field>

            <mat-form-field appearance="outline">
              <mat-label>New Password</mat-label>
              <input matInput [type]="hidePass ? 'password' : 'text'" formControlName="newPassword" placeholder="Minimum 6 characters">
              <button mat-icon-button matSuffix (click)="hidePass = !hidePass" type="button">
                <mat-icon>{{hidePass ? 'visibility_off' : 'visibility'}}</mat-icon>
              </button>
            </mat-form-field>
          </form>
        </div>
      </mat-dialog-content>

      <mat-dialog-actions align="end" class="mt-4 gap-2">
        <button mat-button (click)="dialogRef.close()" [disabled]="loading">Cancel</button>
        
        <button *ngIf="step === 1" mat-raised-button color="primary" 
                [disabled]="forgotForm.invalid || loading" (click)="onRequestToken()">
          <mat-spinner diameter="20" *ngIf="loading" class="mr-2"></mat-spinner>
          Send Token
        </button>

        <button *ngIf="step === 2" mat-raised-button color="primary" 
                [disabled]="resetForm.invalid || loading" (click)="onResetPassword()">
          <mat-spinner diameter="20" *ngIf="loading" class="mr-2"></mat-spinner>
          Reset Password
        </button>
      </mat-dialog-actions>
    </div>
  `,
  styles: [`
    :host { display: block; min-width: 350px; }
    .text-muted { color: #666; font-size: 0.9rem; line-height: 1.4; }
  `]
})
export class ForgotPasswordDialogComponent {
  forgotForm: FormGroup;
  resetForm: FormGroup;
  step = 1;
  loading = false;
  hidePass = true;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private snackBar: MatSnackBar,
    public dialogRef: MatDialogRef<ForgotPasswordDialogComponent>
  ) {
    this.forgotForm = this.fb.group({
      usernameOrEmail: ['', Validators.required]
    });

    this.resetForm = this.fb.group({
      resetToken: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
      newPassword: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onRequestToken() {
    if (this.forgotForm.invalid) return;
    this.loading = true;
    this.authService.forgotPassword(this.forgotForm.value).subscribe({
      next: () => {
        this.snackBar.open('If account exists, token sent successfully', 'Close', { duration: 3000 });
        this.step = 2;
        this.loading = false;
      },
      error: () => {
        this.snackBar.open('Request failed. Please try again.', 'Close', { duration: 3000 });
        this.loading = false;
      }
    });
  }

  onResetPassword() {
    if (this.resetForm.invalid) return;
    this.loading = true;
    
    const payload = {
      username: this.forgotForm.value.usernameOrEmail,
      resetToken: this.resetForm.value.resetToken,
      newPassword: this.resetForm.value.newPassword
    };

    this.authService.resetPassword(payload).subscribe({
      next: () => {
        this.snackBar.open('Password reset successful! You can now login.', 'Close', { duration: 5000 });
        this.dialogRef.close();
      },
      error: (err) => {
        this.snackBar.open(err.error?.message || 'Reset failed. Check token or try again.', 'Close', { duration: 5000 });
        this.loading = false;
      }
    });
  }
}
