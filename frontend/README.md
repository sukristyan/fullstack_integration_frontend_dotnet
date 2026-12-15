# Frontend — Books App (Angular 22)

Dokumentasi lengkap (arsitektur, API, testing) ada di [README utama](../README.md).

```bash
nvm use                       # Node 24 (lihat .nvmrc)
npm install
npm start                     # http://localhost:4200 (backend harus jalan di http://localhost:5250)
npm test -- --watch=false     # unit test
npm run build                 # build production -> dist/frontend
```

Struktur `src/app`:
- `services/` — `auth.service` (login/logout, simpan token), `book.service` (CRUD ke API), `auth.interceptor` (tambah token ke request), `auth.guard` (cek login & role), `book.model`
- `pages/` — `login`, `book-list`, `book-form` (dipakai untuk tambah dan edit)
- `app.routes.ts` — daftar halaman

Catatan: Angular 22 secara default memakai `OnPush` dan tanpa zone.js. Project ini sengaja memakai **zone.js** dan `ChangeDetectionStrategy.Eager` di setiap component supaya variabel biasa (`books = []`, `errorMessage = ''`) langsung memperbarui tampilan tanpa perlu signals.
