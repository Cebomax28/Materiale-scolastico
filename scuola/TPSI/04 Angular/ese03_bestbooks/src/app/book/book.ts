import { Component } from '@angular/core';
import { Input } from '@angular/core';
import { Output } from '@angular/core';
import { NgClass } from '@angular/common';
import { EventEmitter } from '@angular/core';


export interface bookModel{
  author: string,
  country: string,
  pages: number,
  title: string,
  year: number
}


@Component({
  imports: [NgClass],
  selector: '[app-book]',
  styleUrl: './book.css',
  templateUrl: './book.html',
})


export class Book {
  @Input() book!: bookModel;
  @Input() showPages: boolean = false;
  @Output() deletedBookEvent = new EventEmitter<string>();

  onTitleClick(){
    this.deletedBookEvent.emit(this.book.title);
  }


}


