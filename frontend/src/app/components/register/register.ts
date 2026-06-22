import { Component, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.html',
  styleUrls: ['./register.css']
})
export class RegisterComponent {
  username = '';
  email = '';
  password = '';
  phone = '';
  street = '';
  city = '';
  state = '';
  country = '';
  pincode = '';
  error = '';
  success = '';
  loading = false;

  constructor(private http: HttpClient, private router: Router, private cdr: ChangeDetectorRef) {}

  submit() {
    this.error = '';
    this.success = '';

    if (!this.username.trim() || !this.email.trim() || !this.password.trim() || !this.phone.trim()) {
      this.error = 'Username, email, password and phone are required';
      this.cdr.detectChanges();
      return;
    }
    if (this.password.length < 6) {
      this.error = 'Password must be at least 6 characters';
      this.cdr.detectChanges();
      return;
    }
    if (!/^\d{10}$/.test(this.phone)) {
      this.error = 'Phone must be exactly 10 digits';
      this.cdr.detectChanges();
      return;
    }
    if (this.pincode && !/^\d{6}$/.test(this.pincode)) {
      this.error = 'Pincode must be exactly 6 digits';
      this.cdr.detectChanges();
      return;
    }

    this.loading = true;
    this.cdr.detectChanges();

    const dto = {
      username: this.username,
      email: this.email,
      password: this.password,
      phone: this.phone,
      addresses: this.street ? [{ street: this.street, city: this.city, state: this.state, country: this.country, pincode: this.pincode }] : []
    };

    this.http.post<any>(`${environment.apiUrl}/profile/profile`, dto).subscribe({
      next: () => {
        this.loading = false;
        this.success = 'Registered successfully! Redirecting to login...';
        this.cdr.detectChanges();
        setTimeout(() => this.router.navigate(['/login']), 1500);
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || err.error || 'Registration failed. Try again.';
        this.cdr.detectChanges();
      }
    });
  }
}
