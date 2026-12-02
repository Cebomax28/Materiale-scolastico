import { Component } from '@angular/core';
import jsonBook from "./books.json";
import { bookModel, Book } from "../book/book"
import { CommonModule } from '@angular/common'; 
import { FormsModule } from '@angular/forms';


@Component({
  imports: [Book, CommonModule, FormsModule],
  selector: 'app-library',
  styleUrl: './library.css',
  templateUrl: './library.html',
})
export class Library {
  bookList: bookModel[] = jsonBook;
  showPages: boolean = false;
  selectedCountry: string = "";

  private countrySet: Set<string> = new Set(this.bookList.map(book => book.country));
  countryList: string[] = Array.from(this.countrySet);

  onRemoveBook(title: string){
    this.bookList = this.bookList.filter(item => item.title != title)  
  }
}
