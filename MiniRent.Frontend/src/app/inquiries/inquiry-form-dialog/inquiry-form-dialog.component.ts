import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { ApiService } from '../../shared/services/api.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Inject } from '@angular/core';
import { AuthService } from '../../shared/services/auth.service';

@Component({
  selector: 'app-inquiry-form-dialog',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatDialogModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule,
    MatProgressSpinnerModule, MatIconModule
  ],
  templateUrl: './inquiry-form-dialog.component.html',
  styleUrl: './inquiry-form-dialog.component.scss'
})
export class InquiryFormDialogComponent implements OnInit {
  form: FormGroup;
  saving = false;
  properties: any[] = [];

  constructor(
    private fb: FormBuilder,
    private api: ApiService,
    private auth: AuthService,
    private dialogRef: MatDialogRef<InquiryFormDialogComponent>,
    private snackBar: MatSnackBar,
    @Inject(MAT_DIALOG_DATA) public data: { propertyId?: string }
  ) {
    this.form = this.fb.group({
      propertyId: [data?.propertyId || null],
      name: ['', Validators.required],
      countryCode: ['+251', Validators.required],
      phoneNumber: ['', [Validators.required, Validators.pattern(/^\d{9}$/)]],
      email: ['', [Validators.required, Validators.email]],
      message: ['', Validators.required]
    });

    if (this.auth.isAuthenticated()) {
      const user = this.auth.currentUserValue;
      this.form.patchValue({
        name: user?.fullName,
        email: user?.username // Assuming username is email or we add email to user profile
      });
    }
  }

  ngOnInit() {
    this.api.get<any>('/properties', { pageSize: 100 }).subscribe({
      next: (res) => {
        this.properties = res.items;
      }
    });
  }

  save() {
    if (this.form.invalid) return;

    this.saving = true;
    const val = this.form.value;
    const payload = {
      ...val,
      phone: `${val.countryCode}${val.phoneNumber}`
    };
    delete payload.countryCode;
    delete payload.phoneNumber;
    
    this.api.post('/inquiries', payload).subscribe({
      next: () => {
        this.snackBar.open('Inquiry created successfully', 'Close', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: () => this.saving = false
    });
  }
}

