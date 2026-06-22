import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { CartItem } from '../models/models';
import { AuthService } from './auth.service';

@Injectable({ providedIn: 'root' })
export class CartService {
  private base = `${environment.apiUrl}/cart/cart`;

  constructor(private http: HttpClient, private auth: AuthService) {}

  getCart(): Observable<CartItem[]> {
    const userId = this.auth.currentUser!.id;
    return this.http.get<CartItem[]>(`${this.base}/user/${userId}`);
  }

  addToCart(productId: number, quantity: number): Observable<any> {
    return this.http.post(`${this.base}/add`, { productId, quantity }, { responseType: 'text' });
  }

  updateQuantity(itemId: number, newQuantity: number): Observable<any> {
    return this.http.put(`${this.base}/items/${itemId}`, { newQuantity });
  }

  removeItem(itemId: number): Observable<any> {
    return this.http.delete(`${this.base}/items/${itemId}`, { responseType: 'text' });
  }

  clearCart(): Observable<any> {
    const userId = this.auth.currentUser!.id;
    return this.http.delete(`${this.base}/clear/${userId}`, { responseType: 'text' });
  }
}
