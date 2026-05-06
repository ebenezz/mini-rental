import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ApiService } from '../../shared/services/api.service';

@Component({
  selector: 'app-property-feedback',
  standalone: true,
  imports: [CommonModule, FormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatSnackBarModule],
  templateUrl: './feedback.component.html',
  styleUrl: './feedback.component.scss'
})
export class FeedbackComponent implements OnInit {
  @Input() propertyId!: string;
  @Input() canSubmit: boolean = false;

  feedbacks: any[] = [];
  newFeedback = {
    rating: 5,
    comment: ''
  };
  submitting = false;

  constructor(private api: ApiService, private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.loadFeedbacks();
  }

  loadFeedbacks() {
    this.api.get<any[]>(`/feedback/property/${this.propertyId}`).subscribe(res => {
      this.feedbacks = res;
    });
  }

  submitFeedback() {
    if (!this.newFeedback.comment) return;

    this.submitting = true;
    this.api.post('/feedback', {
      propertyId: this.propertyId,
      ...this.newFeedback
    }).subscribe({
      next: () => {
        this.snackBar.open('Thank you for your feedback!', 'Close', { duration: 3000 });
        this.newFeedback = { rating: 5, comment: '' };
        this.loadFeedbacks();
        this.submitting = false;
      },
      error: (err) => {
        this.snackBar.open(err.error?.message || 'Error submitting feedback', 'Close', { duration: 3000 });
        this.submitting = false;
      }
    });
  }

  setRating(r: number) {
    this.newFeedback.rating = r;
  }
}

