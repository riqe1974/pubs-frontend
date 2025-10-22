// src/app/app-routing.module.ts
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PublisherListComponent } from './components/publisher-list/publisher-list.component';
import { TitleListComponent } from './components/title-list/title-list.component';

const routes: Routes = [
  { path: 'publishers', component: PublisherListComponent },
  { path: 'titles', component: TitleListComponent },
  { path: '', redirectTo: '/publishers', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }