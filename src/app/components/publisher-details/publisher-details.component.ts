// src/app/components/publisher-details/publisher-details.component.ts
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { Publisher } from '../../services/publisher.service';

@Component({
  selector: 'app-publisher-details',
  templateUrl: './publisher-details.component.html',
  styleUrls: ['./publisher-details.component.css']
})
export class PublisherDetailsComponent {
  @Input() publisher!: Publisher;
  @Output() deleted = new EventEmitter<string>();
  @Output() edit = new EventEmitter<void>();

  onDelete(): void {
    if (confirm(`Are you sure you want to delete ${this.publisher.pubName}?`)) {
      this.deleted.emit(this.publisher.pubId);
    }
  }

  onEdit(): void {
    this.edit.emit();
  }
}