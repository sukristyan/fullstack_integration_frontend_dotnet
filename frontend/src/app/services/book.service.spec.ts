import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { BookService } from './book.service';

describe('BookService', () => {
  let service: BookService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(BookService);
    http = TestBed.inject(HttpTestingController);
  });

  it('getBooks memanggil GET /api/books', () => {
    service.getBooks().subscribe();
    const req = http.expectOne(service.url);
    expect(req.request.method).toBe('GET');
  });

  it('addBook memanggil POST /api/books', () => {
    service.addBook({ title: 'A', author: 'B', isbn: '1234567890', year: 2020 }).subscribe();
    const req = http.expectOne(service.url);
    expect(req.request.method).toBe('POST');
  });

  it('updateBook memanggil PUT /api/books/1', () => {
    service.updateBook(1, {}).subscribe();
    const req = http.expectOne(service.url + '/1');
    expect(req.request.method).toBe('PUT');
  });

  it('deleteBook memanggil DELETE /api/books/1', () => {
    service.deleteBook(1).subscribe();
    const req = http.expectOne(service.url + '/1');
    expect(req.request.method).toBe('DELETE');
  });
});
