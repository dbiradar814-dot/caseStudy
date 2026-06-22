import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ProductService } from './product.service';
import { environment } from '../../environments/environment';

describe('ProductService', () => {
  let service: ProductService;
  let http: HttpTestingController;

  const mockProducts = [
    { id: 1, name: 'Laptop', description: 'A laptop', categoryId: 1, price: 50000, stock: 10, isActive: true },
    { id: 2, name: 'Phone', description: 'A phone', categoryId: 1, price: 20000, stock: 5, isActive: true },
    { id: 3, name: 'Inactive', description: 'Old', categoryId: 2, price: 100, stock: 0, isActive: false }
  ];

  const mockCategories = [
    { id: 1, name: 'Electronics' },
    { id: 2, name: 'Accessories' }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ProductService]
    });
    service = TestBed.inject(ProductService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getAll should call correct endpoint', () => {
    service.getAll().subscribe(products => {
      expect(products.length).toBe(3);
    });
    const req = http.expectOne(`${environment.apiUrl}/product/product`);
    expect(req.request.method).toBe('GET');
    req.flush(mockProducts);
  });

  it('getById should call correct endpoint', () => {
    service.getById(1).subscribe(p => {
      expect(p.name).toBe('Laptop');
    });
    const req = http.expectOne(`${environment.apiUrl}/product/product/1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockProducts[0]);
  });

  it('getCategories should return categories', () => {
    service.getCategories().subscribe(cats => {
      expect(cats.length).toBe(2);
      expect(cats[0].name).toBe('Electronics');
    });
    const req = http.expectOne(`${environment.apiUrl}/product/category`);
    expect(req.request.method).toBe('GET');
    req.flush(mockCategories);
  });

  it('search should call search endpoint with query param', () => {
    service.search('laptop').subscribe();
    const req = http.expectOne(`${environment.apiUrl}/product/product/search?q=laptop`);
    expect(req.request.method).toBe('GET');
    req.flush([mockProducts[0]]);
  });

  it('create should POST to product endpoint', () => {
    const newProduct = { name: 'Tablet', price: 30000, stock: 8, categoryId: 1, isActive: true };
    service.create(newProduct).subscribe();
    const req = http.expectOne(`${environment.apiUrl}/product/product`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(newProduct);
    req.flush({ id: 4, ...newProduct });
  });

  it('delete should call DELETE endpoint', () => {
    service.delete(1).subscribe();
    const req = http.expectOne(`${environment.apiUrl}/product/product/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush('Deleted');
  });

  it('update should call PUT endpoint', () => {
    service.update(1, { name: 'Updated Laptop' }).subscribe();
    const req = http.expectOne(`${environment.apiUrl}/product/product/1`);
    expect(req.request.method).toBe('PUT');
    req.flush('Updated');
  });
});
