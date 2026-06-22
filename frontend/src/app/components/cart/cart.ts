import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { CartService } from '../../services/cart.service';
import { OrderService } from '../../services/order.service';
import { AuthService } from '../../services/auth.service';
import { CartItem, Address } from '../../models/models';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-cart',
  standalone: false,
  templateUrl: './cart.html',
  styleUrls: ['./cart.css']
})
export class CartComponent implements OnInit {
  items: CartItem[] = [];
  addresses: Address[] = [];
  selectedAddressId: number | null = null;
  message = '';
  error = '';
  loading = false;
  ordering = false;
  showAddressForm = false;

  newAddress = { street: '', city: '', state: '', country: '', pincode: '' };

  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private auth: AuthService,
    private http: HttpClient,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit() {
    this.loadCart();
    this.loadAddresses();
  }

  loadAddresses() {
    this.auth.refreshProfile().subscribe({
      next: user => { this.addresses = user.addresses || []; this.cdr.detectChanges(); },
      error: () => { this.addresses = []; this.cdr.detectChanges(); }
    });
  }

  loadCart() {
    this.loading = true;
    this.cdr.detectChanges();
    const timeout = setTimeout(() => { this.loading = false; this.cdr.detectChanges(); }, 10000);
    this.cartService.getCart().subscribe({
      next: items => { clearTimeout(timeout); this.items = items; this.loading = false; this.cdr.detectChanges(); },
      error: () => { clearTimeout(timeout); this.items = []; this.loading = false; this.cdr.detectChanges(); }
    });
  }

  get total(): number {
    return this.items.reduce((sum, i) => sum + i.price * i.quantity, 0);
  }

  remove(itemId: number) {
    if (!itemId) { this.error = 'Invalid item'; return; }
    this.cartService.removeItem(itemId).subscribe({
      next: () => this.loadCart(),
      error: () => { this.error = 'Failed to remove item'; this.cdr.detectChanges(); }
    });
  }

  clear() {
    this.cartService.clearCart().subscribe({
      next: () => { this.items = []; this.cdr.detectChanges(); },
      error: () => {}
    });
  }

  addAddress() {
    const { street, city, state, country, pincode } = this.newAddress;
    if (!street || !city || !state || !country || !pincode) {
      this.error = 'Please fill all address fields';
      this.cdr.detectChanges();
      return;
    }
    this.http.post<Address>(`${environment.apiUrl}/profile/profile/addresses`, this.newAddress)
      .subscribe({
        next: (address) => {
          this.addresses.push(address);
          this.selectedAddressId = address.addressId;
          this.showAddressForm = false;
          this.newAddress = { street: '', city: '', state: '', country: '', pincode: '' };
          this.message = 'Address added!';
          this.error = '';
          this.cdr.detectChanges();
          setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
        },
        error: () => { this.error = 'Failed to add address'; this.cdr.detectChanges(); }
      });
  }

  cancelAddAddress() {
    this.showAddressForm = false;
    this.newAddress = { street: '', city: '', state: '', country: '', pincode: '' };
    this.error = '';
  }

  buyNowItem(item: CartItem) {
    if (!this.selectedAddressId && this.addresses.length > 0) {
      this.selectedAddressId = this.addresses[0].addressId;
    }
    if (!this.selectedAddressId) {
      this.error = 'Please select a delivery address first';
      this.cdr.detectChanges();
      return;
    }
    this.ordering = true;
    this.error = '';
    this.message = '';
    this.cdr.detectChanges();
    this.orderService.buyNow(this.selectedAddressId, item.productId, item.quantity).subscribe({
      next: (res) => {
        this.ordering = false;
        this.message = `Order placed! Order ID: ${res.orderId}`;
        this.cdr.detectChanges();
        setTimeout(() => this.router.navigate(['/orders']), 1500);
      },
      error: (err) => {
        this.ordering = false;
        this.error = typeof err.error === 'string' ? err.error : err.error?.message || 'Order failed';
        this.cdr.detectChanges();
      }
    });
  }

  placeOrder() {
    if (!this.selectedAddressId) { this.error = 'Please select a delivery address'; return; }
    this.ordering = true;
    this.error = '';
    this.message = '';
    this.cdr.detectChanges();
    this.orderService.placeOrder(this.selectedAddressId).subscribe({
      next: (res) => {
        this.ordering = false;
        this.message = `Order placed! Order ID: ${res.orderId}`;
        this.items = [];
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.ordering = false;
        if (err.error instanceof ProgressEvent) {
          this.error = 'Cannot connect to server';
        } else {
          this.error = typeof err.error === 'string' ? err.error : err.error?.message || 'Order failed';
        }
        this.cdr.detectChanges();
      }
    });
  }
}
