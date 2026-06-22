import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { OrderService } from './order.service';
import { environment } from '../../environments/environment';

describe('OrderService', () => {
  let service: OrderService;
  let http: HttpTestingController;

  const mockOrders = [
    {
      id: 1, userId: 5, customerName: 'John', deliveryAddress: '123 Street, City',
      createdAt: '2024-01-01T00:00:00Z',
      items: [{ productName: 'Laptop', quantity: 1, price: 50000 }]
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [OrderService]
    });
    service = TestBed.inject(OrderService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('placeOrder should POST with addressId', () => {
    service.placeOrder(3).subscribe();
    const req = http.expectOne(`${environment.apiUrl}/orders/order/place`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ addressId: 3 });
    req.flush({ message: 'Order placed successfully.', orderId: 1 });
  });

  it('getMyOrders should GET orders', () => {
    service.getMyOrders().subscribe(orders => {
      expect(orders.length).toBe(1);
      expect(orders[0].id).toBe(1);
    });
    const req = http.expectOne(`${environment.apiUrl}/orders/order`);
    expect(req.request.method).toBe('GET');
    req.flush(mockOrders);
  });

  it('getOrderDetails should GET order by id', () => {
    service.getOrderDetails(1).subscribe(order => {
      expect(order.customerName).toBe('John');
    });
    const req = http.expectOne(`${environment.apiUrl}/orders/order/details/1`);
    expect(req.request.method).toBe('GET');
    req.flush(mockOrders[0]);
  });
});
