import { Component, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  email = '';
  password = '';
  error = '';
  loading = false;

  constructor(
    private http: HttpClient,
    private auth: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  submit() {
    this.error = '';
    this.cdr.detectChanges();

    if (!this.email.trim() || !this.password.trim()) {
      this.error = 'Email and password are required';
      this.cdr.detectChanges();
      return;
    }

    this.loading = true;
    this.cdr.detectChanges();

    this.http.post<any>(`${environment.apiUrl}/profile/auth/login`, {
      email: this.email,
      password: this.password
    }).subscribe({
      next: (res) => {
        this.loading = false;
        if (res && res.token) {
          localStorage.setItem('token', res.token);
          localStorage.setItem('user', JSON.stringify(res.user));
          this.auth.setUser(res.user);
          this.cdr.detectChanges();
          this.router.navigate(['/products']);
        } else {
          this.error = 'Invalid email or password';
          this.cdr.detectChanges();
        }
      },
      error: () => {
        this.loading = false;
        this.error = 'Invalid email or password';
        this.cdr.detectChanges();
      }
    });
  }
}
