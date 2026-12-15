import { ChangeDetectionStrategy, Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  changeDetection: ChangeDetectionStrategy.Eager, // tampilan selalu di-update otomatis
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
})
export class Login {
  username = '';
  password = '';
  errorMessage = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  login() {
    this.errorMessage = '';

    // validasi sederhana
    if (this.username == '' || this.password == '') {
      this.errorMessage = 'Username dan password wajib diisi.';
      return;
    }

    this.loading = true;
    this.auth.login(this.username, this.password).subscribe({
      next: (res) => {
        this.auth.saveLogin(res);
        this.loading = false;
        this.router.navigate(['/books']);
      },
      error: (err) => {
        this.loading = false;
        if (err.status == 401) {
          this.errorMessage = 'Username atau password salah.';
        } else if (err.status == 0) {
          this.errorMessage = 'Server tidak bisa dihubungi. Pastikan backend sudah jalan.';
        } else {
          this.errorMessage = 'Login gagal.';
        }
      },
    });
  }
}
