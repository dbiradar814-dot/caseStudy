import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { AuthService } from './auth.service';
import { environment } from '../../environments/environment';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule, RouterTestingModule],
      providers: [AuthService]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
    localStorage.clear();
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('isLoggedIn should return false when no token', () => {
    expect(service.isLoggedIn).toBeFalse();
  });

  it('isLoggedIn should return true when token exists', () => {
    localStorage.setItem('token', 'test-token');
    expect(service.isLoggedIn).toBeTrue();
  });

  it('isAdmin should return false when user is not admin', () => {
    localStorage.setItem('user', JSON.stringify({ id: 1, username: 'user', email: 'u@test.com', roleId: 2, roleName: 'User' }));
    service['currentUserSubject'].next(service['getStoredUser']());
    expect(service.isAdmin).toBeFalse();
  });

  it('isAdmin should return true when user is admin', () => {
    localStorage.setItem('user', JSON.stringify({ id: 1, username: 'admin', email: 'a@test.com', roleId: 1, roleName: 'Admin' }));
    service['currentUserSubject'].next(service['getStoredUser']());
    expect(service.isAdmin).toBeTrue();
  });

  it('login should store token and user in localStorage', () => {
    const mockResponse = {
      token: 'jwt-token',
      user: { id: 1, username: 'john', email: 'john@test.com', roleName: 'User' }
    };

    service.login({ email: 'john@test.com', password: 'pass123' }).subscribe(res => {
      expect(localStorage.getItem('token')).toBe('jwt-token');
      expect(localStorage.getItem('user')).toContain('john');
    });

    const req = http.expectOne(`${environment.apiUrl}/profile/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);
  });

  it('logout should clear localStorage', () => {
    localStorage.setItem('token', 'test-token');
    localStorage.setItem('user', JSON.stringify({ id: 1 }));
    service.logout();
    http.expectOne(`${environment.apiUrl}/profile/auth/logout`).flush({});
    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('user')).toBeNull();
  });

  it('token getter should return token from localStorage', () => {
    localStorage.setItem('token', 'my-token');
    expect(service.token).toBe('my-token');
  });

  it('token getter should return null when no token', () => {
    expect(service.token).toBeNull();
  });
});
