import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Product, Category } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private base = `${environment.apiUrl}/product`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.base}/product`);
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.base}/product/${id}`);
  }

  search(q: string): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.base}/product/search`, { params: { q } });
  }

  getByCategory(category: string): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.base}/product/category/${category}`);
  }

  getByPriceRange(min: number, max: number): Observable<Product[]> {
    const params = new HttpParams().set('min', min).set('max', max);
    return this.http.get<Product[]>(`${this.base}/product/price-range`, { params });
  }

  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.base}/category`);
  }

  // Admin
  create(product: Partial<Product>): Observable<Product> {
    return this.http.post<Product>(`${this.base}/product`, product);
  }

  update(id: number, product: Partial<Product>): Observable<any> {
    return this.http.put(`${this.base}/product/${id}`, product);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.base}/product/${id}`);
  }

  updateStock(id: number, delta: number): Observable<any> {
    return this.http.patch(`${this.base}/product/${id}/stock`, null, { params: { delta } });
  }

  createCategory(name: string): Observable<Category> {
    return this.http.post<Category>(`${this.base}/category`, { name });
  }

  deleteCategory(id: number): Observable<any> {
    return this.http.delete(`${this.base}/category/${id}`);
  }
}
