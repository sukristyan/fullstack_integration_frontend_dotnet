import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { BookService } from '../../services/book.service';
import { Book } from '../../services/book.model';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager, // tampilan selalu di-update otomatis
  selector: 'app-book-list',
  imports: [RouterLink],
  templateUrl: './book-list.html',
})
export class BookList implements OnInit {
  books: Book[] = [];
  loading = false;
  errorMessage = '';
  isAdmin = false;

  constructor(private bookService: BookService, private auth: AuthService) {}

  ngOnInit() {
    this.isAdmin = this.auth.isAdmin();
    this.loadBooks();
  }

  loadBooks() {
    this.loading = true;
    this.errorMessage = '';

    this.bookService.getBooks().subscribe({
      next: (data) => {
        this.books = data;
        this.loading = false;
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = 'Gagal mengambil data buku (error ' + err.status + ').';
      },
    });
  }

  deleteBook(book: Book) {
    if (!confirm('Yakin hapus buku "' + book.title + '"?')) {
      return;
    }

    this.bookService.deleteBook(book.id).subscribe({
      next: () => {
        alert('Buku berhasil dihapus.');
        this.loadBooks(); // ambil ulang data dari server
      },
      error: (err) => {
        if (err.status == 403) {
          alert('Kamu tidak punya akses untuk menghapus.');
        } else if (err.status == 404) {
          alert('Buku tidak ditemukan.');
        } else {
          alert('Gagal menghapus buku.');
        }
      },
    });
  }
}
