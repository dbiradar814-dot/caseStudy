import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { of, throwError } from 'rxjs';
import { ProductsComponent } from './products';
import { ProductService } from '../../services/product.service';
import { CartService } from '../../services/cart.service';
import { AuthService } from '../../services/auth.service';

describe('ProductsComponent', () => {
  let component: ProductsComponent;
  let fixture: ComponentFixture<ProductsComponent>;
  let productServiceSpy: jasmine.SpyObj<ProductService>;
  let cartServiceSpy: jasmine.SpyObj<CartService>;
  let authServiceSpy: jasmine.SpyObj<AuthService>;

  const mockProducts = [
    { id: 1, name: 'Laptop', description: 'A laptop', categoryId: 1, price: 50000, stock: 10, isActive: true },
    { id: 2, name: 'Phone', description: 'A phone', categoryId: 1, price: 20000, stock: 0, isActive: true },
    { id: 3, name: 'Inactive', description: 'Old', categoryId: 2, price: 100, stock: 5, isActive: false }
  ];

  const mockCategories = [{ id: 1, name: 'Electronics' }, { id: 2, name: 'Accessories' }];

  beforeEach(async () => {
    productServiceSpy = jasmine.createSpyObj('ProductService', ['getAll', 'getCategories']);
    cartServiceSpy = jasmine.createSpyObj('CartService', ['addToCart']);
    authServiceSpy = jasmine.createSpyObj('AuthService', [], { isLoggedIn: true, isAdmin: false });

    productServiceSpy.getAll.and.returnValue(of(mockProducts));
    productServiceSpy.getCategories.and.returnValue(of(mockCategories));

    await TestBed.configureTestingModule({
      declarations: [ProductsComponent],
      imports: [FormsModule, RouterTestingModule, HttpClientTestingModule],
      providers: [
        { provide: ProductService, useValue: productServiceSpy },
        { provide: CartService, useValue: cartServiceSpy },
        { provide: AuthService, useValue: authServiceSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load only active products on init', () => {
    expect(component.products.length).toBe(2);
    expect(component.products.every(p => p.isActive)).toBeTrue();
  });

  it('should load categories on init', () => {
    expect(component.categories.length).toBe(2);
  });

  it('should filter products by search query', () => {
    component.searchQuery = 'laptop';
    component.applyFilters();
    expect(component.filtered.length).toBe(1);
    expect(component.filtered[0].name).toBe('Laptop');
  });

  it('should filter products by category', () => {
    component.selectedCategory = '1';
    component.applyFilters();
    expect(component.filtered.every(p => p.categoryId === 1)).toBeTrue();
  });

  it('should filter products by min price', () => {
    component.minPrice = 30000;
    component.applyFilters();
    expect(component.filtered.every(p => p.price >= 30000)).toBeTrue();
  });

  it('should filter products by max price', () => {
    component.maxPrice = 25000;
    component.applyFilters();
    expect(component.filtered.every(p => p.price <= 25000)).toBeTrue();
  });

  it('should clear filters and show all active products', () => {
    component.searchQuery = 'laptop';
    component.applyFilters();
    component.clearFilters();
    expect(component.filtered.length).toBe(2);
  });

  it('getCategoryName should return correct name', () => {
    expect(component.getCategoryName(1)).toBe('Electronics');
    expect(component.getCategoryName(99)).toBe('');
  });

  it('openProduct should set selectedProduct and reset qty', () => {
    component.openProduct(mockProducts[0]);
    expect(component.selectedProduct).toEqual(mockProducts[0]);
    expect(component.selectedQty).toBe(1);
  });

  it('closeProduct should clear selectedProduct', () => {
    component.selectedProduct = mockProducts[0];
    component.closeProduct();
    expect(component.selectedProduct).toBeNull();
  });

  it('validateQty should return false when qty exceeds stock', () => {
    component.selectedQty = 20;
    const valid = component.validateQty(10);
    expect(valid).toBeFalse();
    expect(component.qtyError).toContain('10');
  });

  it('validateQty should return true for valid qty', () => {
    component.selectedQty = 3;
    const valid = component.validateQty(10);
    expect(valid).toBeTrue();
    expect(component.qtyError).toBe('');
  });

  it('decreaseQty should not go below 1', () => {
    component.selectedQty = 1;
    component.decreaseQty();
    expect(component.selectedQty).toBe(1);
  });

  it('increaseQty should not exceed stock', () => {
    component.selectedQty = 10;
    component.increaseQty(10);
    expect(component.qtyError).toContain('10');
  });

  it('should set loadError on API failure', () => {
    productServiceSpy.getAll.and.returnValue(throwError(() => new Error('Network error')));
    component.ngOnInit();
    expect(component.loadError).toBeTrue();
    expect(component.loading).toBeFalse();
  });
});
