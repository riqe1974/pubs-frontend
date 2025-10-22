// src/app/app.module.ts
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { PublisherListComponent } from './components/publisher-list/publisher-list.component';
import { PublisherDetailsComponent } from './components/publisher-details/publisher-details.component';
import { PublisherFormComponent } from './components/publisher-form/publisher-form.component';
import { TitleListComponent } from './components/title-list/title-list.component'; 

@NgModule({
  declarations: [
    AppComponent,
    PublisherListComponent,
    PublisherDetailsComponent,
    PublisherFormComponent,
    TitleListComponent 
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule, 
    FormsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }