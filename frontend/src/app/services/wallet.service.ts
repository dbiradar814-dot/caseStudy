import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { WalletTransaction } from '../models/models';

@Injectable({ providedIn: 'root' })
export class WalletService {
  private base = `${environment.apiUrl}/wallet/wallet`;

  constructor(private http: HttpClient) {}

  createWallet(): Observable<any> {
    return this.http.post(`${this.base}/create`, {});
  }

  getBalance(): Observable<{ userId: number; balance: number }> {
    return this.http.get<{ userId: number; balance: number }>(`${this.base}/balance`);
  }

  credit(amount: number): Observable<any> {
    return this.http.post(`${this.base}/credit`, { amount });
  }

  getTransactions(): Observable<WalletTransaction[]> {
    return this.http.get<WalletTransaction[]>(`${this.base}/transactions`);
  }
}
