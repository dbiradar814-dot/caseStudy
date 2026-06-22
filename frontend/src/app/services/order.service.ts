import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Order } from '../models/models';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private base = `${environment.apiUrl}/orders/order`;

  constructor(private http: HttpClient) {}

  placeOrder(addressId: number): Observable<any> {
    return this.http.post(`${this.base}/place`, { addressId });
  }

  buyNow(addressId: number, productId: number, quantity: number): Observable<any> {
    return this.http.post(`${this.base}/buy-now`, { addressId, productId, quantity });
  }

  getMyOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.base}`);
  }

  getOrderDetails(orderId: number): Observable<Order> {
    return this.http.get<Order>(`${this.base}/details/${orderId}`);
  }
}
