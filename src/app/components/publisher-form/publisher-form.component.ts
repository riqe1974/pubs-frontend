// src/app/components/publisher-form/publisher-form.component.ts
import { Component, Output, EventEmitter } from '@angular/core';
import { Publisher, PublisherService, CreatePublisher } from '../../services/publisher.service';

@Component({
  selector: 'app-publisher-form',
  templateUrl: './publisher-form.component.html',
  styleUrls: ['./publisher-form.component.css']
})
export class PublisherFormComponent {
  @Output() saved = new EventEmitter<Publisher>();
  @Output() cancel = new EventEmitter<void>();

  publisher: CreatePublisher = {
    pubId: '',
    pubName: '',
    city: '',
    state: '',
    country: ''
  };

  submitting = false;
  error = '';

  constructor(private publisherService: PublisherService) { }

  onSubmit(): void {
    if (!this.isFormValid()) {
      this.error = 'Please fill all required fields';
      return;
    }

    this.submitting = true;
    this.error = '';

    this.publisherService.createPublisher(this.publisher).subscribe({
      next: (result) => {
        this.submitting = false;
        this.saved.emit(result);
        this.resetForm();
      },
      error: (error) => {
        this.submitting = false;
        this.error = 'Error creating publisher: ' + error.message;
        console.error('Error creating publisher', error);
      }
    });
  }

  onCancel(): void {
    this.cancel.emit();
    this.resetForm();
  }

  private isFormValid(): boolean {
    return !!this.publisher.pubId && !!this.publisher.pubName;
  }

  private resetForm(): void {
    this.publisher = {
      pubId: '',
      pubName: '',
      city: '',
      state: '',
      country: ''
    };
  }
}