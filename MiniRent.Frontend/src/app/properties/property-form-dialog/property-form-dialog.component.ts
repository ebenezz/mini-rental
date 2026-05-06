import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { ApiService } from '../../shared/services/api.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { CommonModule } from '@angular/common';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-property-form-dialog',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, MatDialogModule,
    MatFormFieldModule, MatInputModule, MatButtonModule,
    MatProgressSpinnerModule, MatIconModule
  ],
  templateUrl: './property-form-dialog.component.html',
  styleUrl: './property-form-dialog.component.scss'
})
export class PropertyFormDialogComponent implements OnInit {
  form: FormGroup;
  isEdit = false;
  loading = false;
  saving = false;
  selectedFile: File | null = null;
  imagePreview: string | null = null;

  constructor(
    private fb: FormBuilder,
    private api: ApiService,
    private dialogRef: MatDialogRef<PropertyFormDialogComponent>,
    private snackBar: MatSnackBar,
    @Inject(MAT_DIALOG_DATA) public data: { id?: string }
  ) {
    this.isEdit = !!data.id;
    this.form = this.fb.group({
      title: ['', Validators.required],
      address: ['', Validators.required],
      monthlyRent: [0, [Validators.required, Validators.min(1)]],
      areaSqm: [0, Validators.required],
      bedrooms: [1, [Validators.required, Validators.min(1)]],
      floor: [0, Validators.required],
      description: ['']
    });
  }

  ngOnInit() {
    if (this.isEdit) {
      this.loading = true;
      this.api.get<any>(`/properties/${this.data.id}`).subscribe({
        next: (res) => {
          this.form.patchValue(res);
          if (res.imageUrl) {
            // Check if it's already a full URL or relative
            this.imagePreview = res.imageUrl.startsWith('http') 
              ? res.imageUrl 
              : `http://localhost:5193${res.imageUrl}`;
          }
          this.loading = false;
        },
        error: () => this.dialogRef.close()
      });
    }
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      const reader = new FileReader();
      reader.onload = () => this.imagePreview = reader.result as string;
      reader.readAsDataURL(file);
    }
  }

  save() {
    if (this.form.invalid) return;

    this.saving = true;
    const formData = new FormData();
    Object.keys(this.form.value).forEach(key => {
      formData.append(key, this.form.value[key]);
    });
    
    if (this.selectedFile) {
      formData.append('image', this.selectedFile);
    }

    const req = this.isEdit 
      ? this.api.put(`/properties/${this.data.id}`, formData)
      : this.api.post('/properties', formData);

    req.subscribe({
      next: () => {
        this.snackBar.open(`Property ${this.isEdit ? 'updated' : 'created'} successfully`, 'Close', { duration: 3000 });
        this.dialogRef.close(true);
      },
      error: () => this.saving = false
    });
  }
}

