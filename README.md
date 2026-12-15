# Books — Aplikasi Manajemen Data Buku (IF133 Tugas 5: Milestone Full-Stack)

> IF133 Pemrograman .NET — Informatika ITTS — Ganjil 2026/2027

| | |
| --- | --- |
| Nama | Galih Sukristyan Saputra |
| NIM | 1003240006 |
| Program Studi | Informatika |
| Kelas | Eksekutif (Semester 5) |
| Repository | https://github.com/sukristyan/fullstack_integration_frontend_dotnet |

---

## 1. Project Overview

**Masalah:** pencatatan koleksi buku (judul, penulis, ISBN, tahun terbit) masih manual dan tidak ada pembatasan siapa yang boleh mengubah data.

**Tujuan:** aplikasi web untuk mengelola data buku dengan login dan pembagian hak akses.

**User utama:**

| Role | Hak akses |
| --- | --- |
| Admin | Melihat, menambah, mengubah, dan menghapus buku |
| User | Hanya melihat daftar buku |

**Fitur milestone (sudah berjalan):**
- Login dengan JWT dan logout; bila token kedaluwarsa/tidak valid user otomatis kembali ke halaman login
- Daftar buku yang diambil dari database
- Tambah, ubah, hapus buku (khusus Admin), perubahan tersimpan ke database
- Validasi input di frontend **dan** backend, pesan error yang jelas
- Proteksi halaman (route guard) dan endpoint (`[Authorize]`), respons 401/403 ditangani di UI
- Penanganan error terpusat (ProblemDetails) dan logging

## 2. Architecture

```mermaid
flowchart LR
    U[Browser] --> FE["Frontend<br/>Angular 22 (TypeScript)<br/>localhost:4200"]
    FE -- "HTTP JSON + Authorization: Bearer JWT<br/>(HttpClient + authInterceptor)" --> API["Backend<br/>ASP.NET Core Web API (.NET 10)<br/>localhost:5250"]
    API -- "EF Core 10" --> DB[("SQLite<br/>books.db")]
    API -. "POST /api/auth/login<br/>verifikasi hash password, terbitkan JWT" .-> AUTH["Auth<br/>JWT Bearer + PasswordHasher"]
```

| Lapisan | Teknologi | Lokasi |
| --- | --- | --- |
| Frontend | Angular 22 (standalone component, `ngModel` / FormsModule, Router, HttpClient, zone.js) | `frontend/` |
| Backend | ASP.NET Core Web API .NET 10, Controller + DTO | `IF133.Tugas1.Api/` |
| Database | SQLite via Entity Framework Core 10 (code-first, migration) | `IF133.Tugas1.Api/Migrations/` |
| Authentication | JWT Bearer (HS256, 60 menit), password di-hash PBKDF2 (`PasswordHasher`) | `Controllers/AuthController.cs`, `Services/TokenService.cs` |

**Alur request (contoh: tambah buku)**
1. Admin mengisi form di `/books/add` → fungsi `validate()` di `book-form.ts` mengecek input.
2. `BookService.addBook()` mengirim `POST {apiUrl}/books`; `authInterceptor` menambahkan header `Authorization: Bearer <token>`.
3. Backend: CORS → `UseAuthentication` (validasi token) → `UseAuthorization` (cek role Admin) → `[ApiController]` validasi DTO → `BooksController.Create` → EF Core `SaveChangesAsync`.
4. Backend membalas `201 Created` + `BookResponseDto`; frontend menampilkan "Buku berhasil ditambahkan." lalu kembali ke daftar (data diambil ulang dari server).
5. Bila gagal: 400 → daftar pesan validasi dari backend tampil di form; 401 → token dihapus, kembali ke login; 403 → pesan "tidak punya akses".

**Struktur folder**
```
IF133-Tugas1/
├── IF133.Tugas1.Api/            # Backend
│   ├── Controllers/             # AuthController, BooksController
│   ├── Dtos/                    # kontrak request/response API
│   ├── Entities/                # Book, User (model database)
│   ├── Data/AppDbContext.cs
│   ├── Migrations/              # InitialCreate, SeedBooks, AddUsers
│   ├── Services/TokenService.cs # pembuatan JWT
│   ├── Infrastructure/          # GlobalExceptionHandler
│   └── Program.cs               # DI, auth, CORS, middleware pipeline
├── frontend/                    # Frontend Angular
│   └── src/
│       ├── environments/        # apiUrl per environment
│       └── app/
│           ├── services/        # auth.service, auth.interceptor, auth.guard, book.service, book.model
│           ├── pages/           # login, book-list, book-form (tambah & edit)
│           └── app.routes.ts    # daftar halaman + guard
├── bukti/                       # screenshot pengujian (API & frontend)
└── IF133.Tugas2.postman_collection.json
```

### Data Model

```mermaid
erDiagram
    BOOKS {
        int Id PK
        string Title "wajib, maks 200"
        string Author "wajib, maks 100"
        string ISBN "wajib, 10/13 digit"
        int Year "1000 - 2100"
    }
    USERS {
        int Id PK
        string Username "unik"
        string PasswordHash "hash PBKDF2, tidak pernah dikirim ke client"
        string Role "Admin / User"
    }
```

Saat ini kedua tabel belum memiliki relasi (lihat _Known Issues_).

## 3. Prerequisites

| Tool | Versi |
| --- | --- |
| .NET SDK | 10.0 |
| Node.js | 24.x (Angular 22 butuh ≥ 22.22.3 / 24.15; lihat `frontend/.nvmrc`) |
| npm | 11.x |
| Database | SQLite (file, tidak perlu install server) |
| Tools opsional | `dotnet-ef` (sudah ada di `dotnet-tools.json`), Postman |

## 4. Run Backend

```bash
# dari root repository
dotnet restore
dotnet tool restore

# isi secret sekali saja (disimpan di user-secrets, TIDAK di source code)
cd IF133.Tugas1.Api
dotnet user-secrets set "Jwt:Key" "<string acak minimal 32 karakter>"
dotnet user-secrets set "Seed:AdminPassword" "<password admin>"
dotnet user-secrets set "Seed:UserPassword" "<password user>"
cd ..

dotnet build
dotnet run --project IF133.Tugas1.Api --launch-profile http
```

- API: http://localhost:5250 — Swagger: http://localhost:5250/swagger
- **Database** dibuat otomatis: saat startup aplikasi menjalankan migration (`Database.Migrate()`), mengisi 3 buku contoh, dan membuat user awal `admin` (Admin) dan `user` (User) dengan password dari `Seed:*`. File `books.db` tidak di-commit.
- Membuat migration baru: `dotnet ef migrations add <Nama> --project IF133.Tugas1.Api`
- Production: gunakan environment variable (`Jwt__Key`, `Seed__AdminPassword`, `Seed__UserPassword`, `Cors__AllowedOrigins__0`). Bila `Jwt:Key` kosong, aplikasi gagal start dengan pesan jelas.

## 5. Run Frontend

```bash
cd frontend
nvm use            # memakai Node 24 dari .nvmrc
npm install
npm start          # = ng serve → http://localhost:4200
```

- URL API diatur di `src/environments/environment.development.ts` (`apiUrl: 'http://localhost:5250/api'`) untuk development dan `environment.ts` untuk build production.
- Origin `http://localhost:4200` sudah diizinkan di `Cors:AllowedOrigins` (`appsettings.Development.json`).
- Build production: `npm run build` → hasil di `frontend/dist/frontend/`.

## 6. API / Auth

### Endpoint (API contract)

| Method | URL | Akses | Request body | Response | Status |
| --- | --- | --- | --- | --- | --- |
| POST | `/api/auth/login` | publik | `{ username, password }` | `{ accessToken, tokenType, expiresAtUtc, username, role }` | 200 / 400 / 401 |
| GET | `/api/books` | login (semua role) | – | `BookResponseDto[]` | 200 / 401 |
| GET | `/api/books/{id}` | login (semua role) | – | `BookResponseDto` | 200 / 401 / 404 |
| POST | `/api/books` | Admin | `{ title, author, isbn, year }` | `BookResponseDto` + header `Location` | 201 / 400 / 401 / 403 |
| PUT | `/api/books/{id}` | Admin | `{ title, author, isbn, year }` | – | 204 / 400 / 401 / 403 / 404 |
| DELETE | `/api/books/{id}` | Admin | – | – | 204 / 401 / 403 / 404 |

`BookResponseDto` = `{ id, title, author, isbn, year }`. Semua error memakai format **ProblemDetails (RFC 7807)**; error validasi berisi `errors` per field:

```json
{ "title": "One or more validation errors occurred.", "status": 400,
  "errors": { "ISBN": ["ISBN harus 10 atau 13 digit angka."], "Title": ["Title wajib diisi."] },
  "traceId": "..." }
```

Kontrak dijaga konsisten dengan: interface `Book` di `frontend/src/app/services/book.model.ts` yang mengikuti `BookResponseDto`, dokumen OpenAPI/Swagger, dan unit test `book.service.spec.ts` yang memeriksa method + URL tiap endpoint.

### Alur login dan protected request

1. User login di `/login` → `POST /api/auth/login`. Backend memverifikasi hash password; pesan gagal sama untuk "username salah" dan "password salah".
2. Backend menerbitkan JWT (claim `sub`, `name`, `role`; berlaku 60 menit). Frontend menyimpan `token`, `username`, dan `role` di `localStorage`.
3. `authInterceptor` menambahkan `Authorization: Bearer <token>` ke setiap request ke API.
4. Backend memvalidasi signature, issuer, audience, dan lifetime token. `[Authorize]` → harus login; `[Authorize(Roles = "Admin")]` → POST/PUT/DELETE.
5. Di frontend:
   - `authGuard`: halaman `/books` hanya bila sudah login, jika belum → `/login`
   - `adminGuard`: `/books/add` dan `/books/edit/:id` hanya Admin; role User mendapat pesan "Akses ditolak" dan dikembalikan ke `/books`
   - Tombol Tambah/Edit/Hapus disembunyikan untuk role User
   - Respons **401** (token kedaluwarsa/palsu) → token dihapus, kembali ke login; **403** → pesan tidak punya akses

**Authentication vs authorization:** authentication = memastikan siapa user (login, validasi token → 401 bila gagal); authorization = memastikan user boleh melakukan aksi (cek role → 403 bila tidak boleh). Guard di frontend hanya untuk UX; keamanan sebenarnya tetap di backend.

### Validasi, error handling, logging, CORS

- **Validasi** dua lapis dengan aturan yang sama: fungsi `validate()` di frontend (`book-form.ts`) dan data annotation pada `BookCreateDto` di backend. Backend tetap memvalidasi karena request bisa dikirim tanpa melalui UI (misalnya lewat Postman); pesan error 400 dari backend juga ditampilkan di form.
- **Error handling:** 400 validasi otomatis oleh `[ApiController]`; 404 `ProblemDetails` dengan id; 401/403 via `UseStatusCodePages`; exception tak terduga → `GlobalExceptionHandler` mencatat stack trace **hanya di log**, client menerima 500 generik + `traceId`.
- **Logging:** `ILogger` — info untuk create/update/delete (id + username), warning untuk 404 dan login gagal, error untuk exception. Password, token, dan secret tidak pernah dicatat.
- **CORS:** hanya origin di `Cors:AllowedOrigins` (dev: `localhost:4200`, `3000`, `5173`; production kosong sampai diisi), hanya method GET/POST/PUT/DELETE dan header `Content-Type`/`Authorization`. Membuka semua origin (`*`) berisiko: situs mana pun bisa memanggil API dari browser korban.

## 7. Testing

### Ringkasan

| Jenis | Alat | Jumlah | Status |
| --- | --- | --- | --- |
| Unit test frontend | Vitest (`ng test`) | 4 test (`book.service.spec.ts`) | ✅ semua lulus |
| Uji UI end-to-end (UI → API → DB) | Browser otomatis (Playwright, dijalankan lokal) | 19 skenario | ✅ semua lulus |
| Pengujian API | Swagger + curl + Postman collection | 17 skenario | ✅ semua sesuai |
| Build | `dotnet build`, `ng build` | – | ✅ berhasil tanpa error |

Menjalankan:
```bash
dotnet build                                   # backend
cd frontend && npm test -- --watch=false       # unit test frontend
cd frontend && npm run build                   # build frontend
```

### Skenario demo (UI end-to-end)

| No | Skenario | Expected | Hasil | Bukti |
| --- | --- | --- | --- | --- |
| 1 | Buka aplikasi tanpa login | Diarahkan ke `/login` | ✅ | `bukti/frontend/f01_login.png` |
| 2 | Login dengan form kosong | Pesan "Username dan password wajib diisi." | ✅ | – |
| 3 | Login password salah | Pesan "Username atau password salah." (401) | ✅ | `f02_login_gagal.png` |
| 4 | Login Admin → daftar buku | Token tersimpan, data tampil dari database | ✅ | `f03_list_admin.png` |
| 5 | Tambah buku dengan input invalid | Daftar pesan validasi, request tidak dikirim | ✅ | `f04_validasi_frontend.png` |
| 6 | Tambah buku valid | 201, buku baru tampil di tabel | ✅ | `f05_create_berhasil.png` |
| 7 | Edit buku | 204, perubahan tersimpan di DB (dicek via GET API) | ✅ | `f06_update_berhasil.png` |
| 8 | Hapus buku | 204, hilang dari tabel, GET API → 404 | ✅ | `f07_delete_berhasil.png` |
| 9 | Buka edit id yang tidak ada | Pesan "Buku tidak ditemukan." | ✅ | – |
| 10 | Login role User | Tombol tambah/edit/hapus tidak tampil | ✅ | `f08_list_role_user.png` |
| 11 | Role User membuka `/books/add` | Ditolak guard, pesan "Akses ditolak" | ✅ | – |
| 12 | Role User `POST /api/books` langsung ke API | 403 | ✅ | `bukti/09_post_role_user_403.png` |
| 13 | Input invalid dikirim langsung ke API | 400 + pesan per field | ✅ | `bukti/07_post_invalid_400.png` |
| 14 | Token palsu di localStorage | 401 → token dihapus, kembali ke login | ✅ | – |
| 15 | Membuka `/books/add` tanpa login | Diarahkan ke `/login` | ✅ | – |

### Pengujian API (Swagger/curl/Postman)

Collection: `IF133.Tugas2.postman_collection.json` (isi variabel `adminPassword` dan `userPassword`, jalankan berurutan). Screenshot di `bukti/`.

| No | Skenario | Request | Status |
| --- | --- | --- | --- |
| 1 | Login valid | POST /api/auth/login | 200 |
| 2 | Login password salah | POST /api/auth/login | 401 |
| 3 | GET tanpa token | GET /api/books | 401 |
| 4 | Token palsu | GET /api/books | 401 |
| 5 | GET semua | GET /api/books | 200 |
| 6 | GET id valid | GET /api/books/2 | 200 |
| 7 | GET id tidak ada | GET /api/books/999 | 404 |
| 8 | POST valid (Admin) | POST /api/books | 201 |
| 9 | POST invalid | POST /api/books | 400 |
| 10 | POST JSON rusak | POST /api/books | 400 |
| 11 | POST sebagai User | POST /api/books | 403 |
| 12 | PUT valid (Admin) | PUT /api/books/{id} | 204 |
| 13 | DELETE sebagai User | DELETE /api/books/{id} | 403 |
| 14 | DELETE (Admin) | DELETE /api/books/{id} | 204 |
| 15 | CORS origin diizinkan (`localhost:4200`) | OPTIONS /api/books | 204 + `Access-Control-Allow-Origin` |
| 16 | CORS origin lain | OPTIONS /api/books | tanpa header CORS (browser memblokir) |
| 17 | Error tak terduga | GET /api/books (tabel sengaja di-rename) | 500 generik + `traceId` |

### Unit test frontend

`frontend/src/app/services/book.service.spec.ts` memastikan `getBooks`, `addBook`, `updateBook`, dan `deleteBook` memanggil method HTTP dan URL yang sesuai dengan API contract.

## 8. Known Issues

| Issue | Severity | Dampak | Workaround / Rencana |
| --- | --- | --- | --- |
| Data model belum memiliki relasi (Books dan Users berdiri sendiri) | Medium | ERD sederhana, tidak ada informasi siapa pembuat data | Tambah entity `Category` (1–N Book) dan/atau `CreatedByUserId` |
| Belum ada automated test backend (unit/integration) | Medium | Regression API dicek manual via Postman/Swagger | Tambah project xUnit + `WebApplicationFactory` |
| Unit test frontend baru mencakup `BookService` | Low | Komponen & guard belum diuji otomatis | Tambah test untuk login, guard, dan form |
| Token disimpan di `localStorage` | Low | Rentan dicuri bila ada celah XSS | Angular sudah escape output; pertimbangkan cookie HttpOnly |
| Tidak ada refresh token; masa berlaku token tidak dicek di frontend | Low | Setelah 60 menit request pertama gagal 401, lalu user diarahkan login ulang | Tambah refresh token / cek `expiresAtUtc` |
| Daftar buku tanpa paging dan pencarian | Low | Lambat/kurang praktis bila data sangat banyak | Tambah query `?page=&search=` di API |
| ISBN boleh duplikat | Low | Buku yang sama bisa tercatat dua kali | Tambah unique index + respons 409 Conflict |
| Notifikasi & konfirmasi memakai `alert()`/`confirm()` bawaan browser | Low | Tampilan kurang konsisten | Ganti dengan komponen toast/dialog |
| `apiBaseUrl` production masih `/api` | Low | Build production butuh reverse proxy/hosting satu domain | Isi URL API saat deploy |

## 9. Next Milestone (menuju UAS)

Prioritas utama:
1. **Perkaya data model**: entity `Category` dengan relasi ke `Book` dan constraint (unique ISBN), beserta migration, endpoint, dan halaman frontend.
2. **Automated test backend**: integration test untuk endpoint auth & books (happy + negative path), dijalankan sebelum merge.
3. **Peningkatan fitur dan UX**: pencarian & paging, manajemen user oleh Admin, notifikasi/dialog yang lebih rapi, serta persiapan deploy (konfigurasi production, CORS origin production).
