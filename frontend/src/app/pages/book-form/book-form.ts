import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BookService } from '../../services/book.service';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager, // tampilan selalu di-update otomatis
  selector: 'app-book-form',
  imports: [FormsModule, RouterLink],
  templateUrl: './book-form.html',
})
export class BookForm implements OnInit {
  id = 0; // 0 = tambah, selain 0 = edit
  title = '';
  author = '';
  isbn = '';
  year = 2025;

  errors: string[] = [];
  saving = false;

  constructor(
    private bookService: BookService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    // kalau url-nya /books/edit/5, berarti mode edit
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.id = Number(idParam);
      this.loadBook();
    }
  }

  loadBook() {
    this.bookService.getBook(this.id).subscribe({
      next: (book) => {
        this.title = book.title;
        this.author = book.author;
        this.isbn = book.isbn;
        this.year = book.year;
      },
      error: (err) => {
        if (err.status == 404) {
          alert('Buku tidak ditemukan.');
        } else {
          alert('Gagal mengambil data buku.');
        }
        this.router.navigate(['/books']);
      },
    });
  }

  // validasi di frontend (aturannya sama dengan backend)
  validate() {
    this.errors = [];

    if (this.title.trim() == '') {
      this.errors.push('Judul wajib diisi.');
    }
    if (this.author.trim() == '') {
      this.errors.push('Penulis wajib diisi.');
    }
    if (this.isbn.length != 10 && this.isbn.length != 13) {
      this.errors.push('ISBN harus 10 atau 13 digit angka.');
    } else if (isNaN(Number(this.isbn))) {
      this.errors.push('ISBN harus 10 atau 13 digit angka.');
    }
    if (this.year < 1000 || this.year > 2100) {
      this.errors.push('Tahun harus antara 1000 dan 2100.');
    }

    return this.errors.length == 0;
  }

  save() {
    if (!this.validate()) {
      return;
    }

    const book = {
      title: this.title,
      author: this.author,
      isbn: this.isbn,
      year: this.year,
    };

    this.saving = true;

    if (this.id == 0) {
      // tambah buku baru
      this.bookService.addBook(book).subscribe({
        next: () => {
          alert('Buku berhasil ditambahkan.');
          this.router.navigate(['/books']);
        },
        error: (err) => this.showError(err),
      });
    } else {
      // update buku
      this.bookService.updateBook(this.id, book).subscribe({
        next: () => {
          alert('Buku berhasil diubah.');
          this.router.navigate(['/books']);
        },
        error: (err) => this.showError(err),
      });
    }
  }

  // tampilkan error dari backend
  showError(err: any) {
    this.saving = false;
    this.errors = [];

    if (err.status == 400 && err.error.errors) {
      // error validasi dari backend, bentuknya { Title: ["..."], ISBN: ["..."] }
      for (const field in err.error.errors) {
        for (const msg of err.error.errors[field]) {
          this.errors.push(msg);
        }
      }
    } else if (err.status == 403) {
      this.errors.push('Kamu tidak punya akses (hanya Admin).');
    } else if (err.status == 404) {
      this.errors.push('Buku tidak ditemukan.');
    } else {
      this.errors.push('Terjadi kesalahan (error ' + err.status + ').');
    }
  }
}
