import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  constructor(private http: HttpClient) {}

  // kirim username & password ke backend, hasilnya token JWT
  login(username: string, password: string) {
    return this.http.post<any>(environment.apiUrl + '/auth/login', { username, password });
  }

  // simpan data login ke localStorage
  saveLogin(data: any) {
    localStorage.setItem('token', data.accessToken);
    localStorage.setItem('username', data.username);
    localStorage.setItem('role', data.role);
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    localStorage.removeItem('role');
  }

  getToken() {
    return localStorage.getItem('token');
  }

  getUsername() {
    return localStorage.getItem('username');
  }

  getRole() {
    return localStorage.getItem('role');
  }

  isLoggedIn() {
    return this.getToken() != null;
  }

  isAdmin() {
    return this.getRole() == 'Admin';
  }
}
