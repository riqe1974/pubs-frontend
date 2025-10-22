import { Component, OnInit } from '@angular/core';
import { Title, TitleService } from '../../services/title.service'; 

@Component({
  selector: 'app-title-list',
  templateUrl: './title-list.component.html',
  styleUrls: ['./title-list.component.css']
})
export class TitleListComponent implements OnInit {
  titles: Title[] = []; 
  loading = false; 
  error = ''; 

  constructor(private titleService: TitleService) { }

  ngOnInit(): void {
    this.loadTitles();
  }

  loadTitles(): void {
    this.loading = true;
    this.error = '';
    
    this.titleService.getTitles().subscribe({
      next: (data: Title[]) => { 
        this.titles = data;
        this.loading = false;
      },
      error: (error: any) => { 
        this.error = 'Error loading titles';
        this.loading = false;
        console.error('Error loading titles', error);
      }
    });
  }
}