import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { ApiService } from '../../shared/services/api.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CommonModule } from '@angular/common';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-rental-form-dialog',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatDialogModule,
    MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule,
    MatDatepickerModule, MatNativeDateModule, MatProgressSpinnerModule,
    MatIconModule
  ],
  templateUrl: './rental-form-dialog.component.html',
  styleUrl: './rental-form-dialog.component.scss'
})
export class RentalFormDialogComponent implements OnInit {
  form: FormGroup;
  isEdit = false;
  loading = false;
  saving = false;
  availableProperties: any[] = [];

  constructor(
    private fb: FormBuilder,
    private api: ApiService,
    private dialogRef: MatDialogRef<RentalFormDialogComponent>,
    private snackBar: MatSnackBar,
    @Inject(MAT_DIALOG_DATA) public data: { id?: string }
  ) {
    this.isEdit = !!data.id;
    this.form = this.fb.group({
      propertyId: [{value: '', disabled: this.isEdit}, Validators.required],
      tenantName: ['', Validators.required],
      countryCode: ['+251', Validators.required],
      phoneNumber: ['', [Validators.required, Validators.pattern(/^\d{9}$/)]],
      startDate: [{value: new Date().toISOString().split('T')[0], disabled: this.isEdit}, Validators.required],
      deposit: [{value: 0, disabled: this.isEdit}, [Validators.required, Validators.min(0)]],
      monthlyRent: [{value: 0, disabled: this.isEdit}, [Validators.required, Validators.min(1)]],
      notes: ['']
    });
  }

  ngOnInit() {
    if (this.isEdit) {
      this.loading = true;
      this.api.get<any>(`/rentals/${this.data.id}`).subscribe({
        next: (res) => {
          this.form.patchValue({
            tenantName: res.tenantName,
            phoneNumber: res.tenantPhone.replace('+251', ''),
            notes: res.notes
          });
          this.loading = false;
        },
        error: () => this.dialogRef.close()
      });
    } else {
      // Load available properties for new rental
      this.api.get<any>('/properties', { status: 'Available', pageSize: 100 }).subscribe({
        next: (res) => {
          this.availableProperties = res.items;
          if (this.availableProperties.length > 0) {
            // Auto-select first and set rent
            const first = this.availableProperties[0];
            this.form.patchValue({ propertyId: first.id, monthlyRent: first.monthlyRent });
          }
        }
      });
      
      // Update rent when property changes
      this.form.get('propertyId')?.valueChanges.subscribe(id => {
        const prop = this.availableProperties.find(p => p.id === id);
        if (prop) this.form.patchValue({ monthlyRent: prop.monthlyRent });
      });
    }
  }

  save() {
    if (this.form.invalid) return;

    this.saving = true;
    const rawValue = this.form.getRawValue();
    const formattedPhone = `${rawValue.countryCode}${rawValue.phoneNumber}`;

    const payload = this.isEdit 
      ? { 
          tenantName: rawValue.tenantName, 
          tenantPhone: formattedPhone, 
          notes: rawValue.notes 
        }
      : {
          ...rawValue,
          tenantPhone: formattedPhone
        };

    const req = this.isEdit 
      ? this.api.put(`/rentals/${this.data.id}`, payload)
      : this.api.post('/rentals', payload);

    req.subscribe({
      next: () => {
        this.snackBar.open(`Rental ${this.isEdit ? 'updated' : 'created'} successfully`, 'Close', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: () => this.saving = false
    });
  }
}

