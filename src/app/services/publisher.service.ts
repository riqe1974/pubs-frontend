// src/app/services/publisher.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Publisher {
  pubId: string;
  pubName: string;
  city: string;
  state: string;
  country: string;
  titlesCount: number;
}

export interface CreatePublisher {
  pubId: string;
  pubName: string;
  city: string;
  state: string;
  country: string;
}

@Injectable({
  providedIn: 'root'
})
export class PublisherService {
  private apiUrl = 'https://localhost:7146/api/publishers';

  constructor(private http: HttpClient) { }

  getPublishers(): Observable<Publisher[]> {
    return this.http.get<Publisher[]>(this.apiUrl);
  }

  getPublisher(id: string): Observable<Publisher> {
    return this.http.get<Publisher>(`${this.apiUrl}/${id}`);
  }

  getPublisherTitles(publisherId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${publisherId}/titles`);
  }

  createPublisher(publisher: CreatePublisher): Observable<Publisher> {
    return this.http.post<Publisher>(this.apiUrl, publisher);
  }

  updatePublisher(id: string, publisher: Partial<Publisher>): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, publisher);
  }

  deletePublisher(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}