import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { WalletService } from './wallet.service';
import { environment } from '../../environments/environment';

describe('WalletService', () => {
  let service: WalletService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [WalletService]
    });
    service = TestBed.inject(WalletService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('getBalance should GET balance', () => {
    service.getBalance().subscribe(res => {
      expect(res.balance).toBe(1000);
    });
    const req = http.expectOne(`${environment.apiUrl}/wallet/wallet/balance`);
    expect(req.request.method).toBe('GET');
    req.flush({ userId: 5, balance: 1000 });
  });

  it('credit should POST amount', () => {
    service.credit(500).subscribe(res => {
      expect(res.balance).toBe(1500);
    });
    const req = http.expectOne(`${environment.apiUrl}/wallet/wallet/credit`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ amount: 500 });
    req.flush({ userId: 5, balance: 1500 });
  });

  it('createWallet should POST to create', () => {
    service.createWallet().subscribe(res => {
      expect(res.balance).toBe(0);
    });
    const req = http.expectOne(`${environment.apiUrl}/wallet/wallet/create`);
    expect(req.request.method).toBe('POST');
    req.flush({ userId: 5, balance: 0 });
  });

  it('getTransactions should GET transactions', () => {
    const mockTx = [
      { id: 1, type: 'Credit', amount: 500, occurredAtUtc: '2024-01-01T00:00:00Z' }
    ];
    service.getTransactions().subscribe(txs => {
      expect(txs.length).toBe(1);
      expect(txs[0].type).toBe('Credit');
    });
    const req = http.expectOne(`${environment.apiUrl}/wallet/wallet/transactions`);
    expect(req.request.method).toBe('GET');
    req.flush(mockTx);
  });
});
