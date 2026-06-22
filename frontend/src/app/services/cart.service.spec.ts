import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { CartService } from './cart.service';
import { AuthService } from './auth.service';
import { environment } from '../../environments/environment';

describe('CartService', () => {
  let service: CartService;
  let http: HttpTestingController;
  let authSpy: jasmine.SpyObj<AuthService>;

  const mockCartItems = [
    { itemId: 1, productId: 101, productName: 'Laptop', quantity: 2, price: 50000 },
    { itemId: 2, productId: 102, productName: 'Phone', quantity: 1, price: 20000 }
  ];

  beforeEach(() => {
    authSpy = jasmine.createSpyObj('AuthService', [], {
      currentUser: { id: 5, username: 'john', email: 'john@test.com', roleId: 2, roleName: 'User' },
      token: 'test-token'
    });

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        CartService,
        { provide: AuthService, useValue: authSpy }
      ]
    });
    service = TestBed.inject(CartService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getCart should call correct endpoint with userId', () => {
    service.getCart().subscribe(items => {
      expect(items.length).toBe(2);
    });
    const req = http.expectOne(`${environment.apiUrl}/cart/cart/user/5`);
    expect(req.request.method).toBe('GET');
    req.flush(mockCartItems);
  });

  it('addToCart should POST with productId and quantity', () => {
    service.addToCart(101, 3).subscribe();
    const req = http.expectOne(`${environment.apiUrl}/cart/cart/add`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ productId: 101, quantity: 3 });
    req.flush('Item added to cart');
  });

  it('removeItem should call DELETE with itemId', () => {
    service.removeItem(1).subscribe();
    const req = http.expectOne(`${environment.apiUrl}/cart/cart/items/1`);
    expect(req.request.method).toBe('DELETE');
    req.flush('Item removed');
  });

  it('clearCart should call DELETE with userId', () => {
    service.clearCart().subscribe();
    const req = http.expectOne(`${environment.apiUrl}/cart/cart/clear/5`);
    expect(req.request.method).toBe('DELETE');
    req.flush('Cart cleared');
  });
});
