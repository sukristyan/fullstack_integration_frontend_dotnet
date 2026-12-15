import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Book } from './book.model';

@Injectable({ providedIn: 'root' })
export class BookService {
  url = environment.apiUrl + '/books';

  constructor(private http: HttpClient) {}

  // GET /api/books
  getBooks() {
    return this.http.get<Book[]>(this.url);
  }

  // GET /api/books/{id}
  getBook(id: number) {
    return this.http.get<Book>(this.url + '/' + id);
  }

  // POST /api/books
  addBook(book: any) {
    return this.http.post<Book>(this.url, book);
  }

  // PUT /api/books/{id}
  updateBook(id: number, book: any) {
    return this.http.put(this.url + '/' + id, book);
  }

  // DELETE /api/books/{id}
  deleteBook(id: number) {
    return this.http.delete(this.url + '/' + id);
  }
}
