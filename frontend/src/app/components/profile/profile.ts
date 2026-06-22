import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { Address, User } from '../../models/models';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-profile',
  standalone: false,
  templateUrl: './profile.html',
  styleUrls: ['./profile.css']
})
export class ProfileComponent implements OnInit {
  user: User | null = null;
  loading = false;
  message = '';
  error = '';

  oldPassword = '';
  newPassword = '';
  confirmPassword = '';
  showPasswordForm = false;

  showAddressForm = false;
  newAddress = { street: '', city: '', state: '', country: '', pincode: '' };

  private base = `${environment.apiUrl}/profile/profile`;

  constructor(private auth: AuthService, private http: HttpClient, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.loadProfile();
  }

  loadProfile() {
    this.loading = true;
    this.cdr.detectChanges();
    this.auth.refreshProfile().subscribe({
      next: user => { this.user = user; this.loading = false; this.cdr.detectChanges(); },
      error: () => { this.loading = false; this.cdr.detectChanges(); }
    });
  }

  changePassword() {
    this.error = '';
    if (!this.oldPassword || !this.newPassword) { this.error = 'Fill in all password fields'; return; }
    if (this.newPassword !== this.confirmPassword) { this.error = 'New passwords do not match'; return; }
    if (this.newPassword.length < 6) { this.error = 'Password must be at least 6 characters'; return; }

    this.http.put(`${this.base}/changePassword`, null, {
      params: { oldPassword: this.oldPassword, newPassword: this.newPassword },
      responseType: 'text'
    }).subscribe({
      next: () => {
        this.message = 'Password changed successfully!';
        this.oldPassword = ''; this.newPassword = ''; this.confirmPassword = '';
        this.showPasswordForm = false;
        this.cdr.detectChanges();
        setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 3000);
      },
      error: () => { this.error = 'Incorrect current password'; this.cdr.detectChanges(); }
    });
  }

  addAddress() {
    const { street, city, state, country, pincode } = this.newAddress;
    if (!street || !city || !state || !country || !pincode) { this.error = 'Fill all address fields'; return; }
    if (!/^\d{6}$/.test(pincode)) { this.error = 'Pincode must be exactly 6 digits'; return; }

    this.http.post<Address>(`${this.base}/addresses`, this.newAddress).subscribe({
      next: (address) => {
        this.user!.addresses = [...(this.user!.addresses || []), address];
        this.newAddress = { street: '', city: '', state: '', country: '', pincode: '' };
        this.showAddressForm = false;
        this.message = 'Address added!';
        this.error = '';
        this.cdr.detectChanges();
        setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
      },
      error: () => { this.error = 'Failed to add address'; this.cdr.detectChanges(); }
    });
  }

  deleteAddress(addressId: number) {
    this.http.delete(`${this.base}/addresses/${addressId}`, { responseType: 'text' }).subscribe({
      next: () => {
        this.user!.addresses = this.user!.addresses!.filter(a => a.addressId !== addressId);
        this.message = 'Address removed';
        this.cdr.detectChanges();
        setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
      },
      error: () => { this.error = 'Failed to delete address'; this.cdr.detectChanges(); }
    });
  }

  cancelAddAddress() {
    this.showAddressForm = false;
    this.newAddress = { street: '', city: '', state: '', country: '', pincode: '' };
    this.error = '';
  }

  cancelPasswordChange() {
    this.showPasswordForm = false;
    this.oldPassword = ''; this.newPassword = ''; this.confirmPassword = '';
    this.error = '';
  }

  logout() {
    this.auth.logout();
  }
}
