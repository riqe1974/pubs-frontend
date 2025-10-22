import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Title {
  titleId: string;
  titleName: string;
  type: string;
  pubId: string;
  price: number | null;
  advance: number | null;
  royalty: number | null;
  ytdSales: number | null;
  notes: string;
  pubDate: string;
  publisherName: string;
}

export interface CreateTitle {
  titleId: string;
  titleName: string;
  type: string;
  pubId: string;
  price: number | null;
  advance: number | null;
  royalty: number | null;
  notes: string;
}

@Injectable({
  providedIn: 'root' // INJEÇÃO AUTOMÁTICA
})
export class TitleService {
  private apiUrl = 'https://localhost:7146/api/titles';

  constructor(private http: HttpClient) { }

  getTitles(): Observable<Title[]> {
    return this.http.get<Title[]>(this.apiUrl);
  }

  getTitle(id: string): Observable<Title> {
    return this.http.get<Title>(`${this.apiUrl}/${id}`);
  }

  createTitle(title: CreateTitle): Observable<Title> {
    return this.http.post<Title>(this.apiUrl, title);
  }

  updateTitle(id: string, title: Partial<Title>): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, title);
  }

  deleteTitle(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}