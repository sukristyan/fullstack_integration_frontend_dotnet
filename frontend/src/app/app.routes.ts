import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { BookList } from './pages/book-list/book-list';
import { BookForm } from './pages/book-form/book-form';
import { authGuard, adminGuard } from './services/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'books', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'books', component: BookList, canActivate: [authGuard] },
  { path: 'books/add', component: BookForm, canActivate: [adminGuard] },
  { path: 'books/edit/:id', component: BookForm, canActivate: [adminGuard] },
  { path: '**', redirectTo: 'books' },
];
