// src/app/components/publisher-list/publisher-list.component.ts
import { Component, OnInit } from '@angular/core';
import { Publisher, PublisherService } from '../../services/publisher.service';

@Component({
  selector: 'app-publisher-list',
  templateUrl: './publisher-list.component.html',
  styleUrls: ['./publisher-list.component.css']
})
export class PublisherListComponent implements OnInit {
  publishers: Publisher[] = [];
  selectedPublisher: Publisher | null = null;
  showCreateForm = false;
  loading = false;
  error = '';

  constructor(private publisherService: PublisherService) { }

  ngOnInit(): void {
    this.loadPublishers();
  }

  loadPublishers(): void {
    this.loading = true;
    this.publisherService.getPublishers().subscribe({
      next: (data) => {
        this.publishers = data;
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Error loading publishers';
        this.loading = false;
        console.error('Error loading publishers', error);
      }
    });
  }

  selectPublisher(publisher: Publisher): void {
    this.selectedPublisher = publisher;
    this.showCreateForm = false;
  }

  createNew(): void {
    this.selectedPublisher = null;
    this.showCreateForm = true;
  }

  onPublisherSaved(publisher: Publisher): void {
    this.loadPublishers();
    this.showCreateForm = false;
    this.selectPublisher(publisher);
  }

  onCancel(): void {
    this.showCreateForm = false;
  }

  deletePublisher(id: string): void {
    if (confirm('Are you sure you want to delete this publisher?')) {
      this.publisherService.deletePublisher(id).subscribe({
        next: () => {
          this.publishers = this.publishers.filter(p => p.pubId !== id);
          this.selectedPublisher = null;
        },
        error: (error) => {
          this.error = 'Error deleting publisher';
          console.error('Error deleting publisher', error);
        }
      });
    }
  }
}