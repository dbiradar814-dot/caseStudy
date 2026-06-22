import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { RegisterComponent } from './register';

describe('RegisterComponent', () => {
  let component: RegisterComponent;
  let fixture: ComponentFixture<RegisterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [RegisterComponent],
      imports: [FormsModule, RouterTestingModule, HttpClientTestingModule]
    }).compileComponents();

    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show error when required fields are empty', () => {
    component.submit();
    expect(component.error).toBe('Username, email, password and phone are required');
  });

  it('should show error when password is less than 6 characters', () => {
    component.username = 'john';
    component.email = 'john@test.com';
    component.password = '123';
    component.phone = '9999999999';
    component.submit();
    expect(component.error).toBe('Password must be at least 6 characters');
  });

  it('should show error when phone is not 10 digits', () => {
    component.username = 'john';
    component.email = 'john@test.com';
    component.password = 'pass123';
    component.phone = '12345';
    component.submit();
    expect(component.error).toBe('Phone must be exactly 10 digits');
  });

  it('should show error when pincode is not 6 digits', () => {
    component.username = 'john';
    component.email = 'john@test.com';
    component.password = 'pass123';
    component.phone = '9999999999';
    component.pincode = '123';
    component.submit();
    expect(component.error).toBe('Pincode must be exactly 6 digits');
  });

  it('should set loading true when all fields are valid', () => {
    component.username = 'john';
    component.email = 'john@test.com';
    component.password = 'pass123';
    component.phone = '9999999999';
    component.submit();
    expect(component.loading).toBeTrue();
  });
});
