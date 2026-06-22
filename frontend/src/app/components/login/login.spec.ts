import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { LoginComponent } from './login';
import { AuthService } from '../../services/auth.service';

describe('LoginComponent', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [LoginComponent],
      imports: [FormsModule, RouterTestingModule, HttpClientTestingModule],
      providers: [AuthService]
    }).compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show error when email is empty', () => {
    component.email = '';
    component.password = 'pass123';
    component.submit();
    expect(component.error).toBe('Email and password are required');
    expect(component.loading).toBeFalse();
  });

  it('should show error when password is empty', () => {
    component.email = 'test@test.com';
    component.password = '';
    component.submit();
    expect(component.error).toBe('Email and password are required');
    expect(component.loading).toBeFalse();
  });

  it('should set loading to true when form is valid and submitted', () => {
    component.email = 'test@test.com';
    component.password = 'pass123';
    component.submit();
    expect(component.loading).toBeTrue();
  });

  it('should clear error on new submit', () => {
    component.error = 'Previous error';
    component.email = 'test@test.com';
    component.password = 'pass123';
    component.submit();
    expect(component.error).toBe('');
  });
});
