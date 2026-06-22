import { Component, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
import { Router } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { CartService } from '../../services/cart.service';
import { AuthService } from '../../services/auth.service';
import { Product, Category } from '../../models/models';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-products',
  standalone: false,
  templateUrl: './products.html',
  styleUrls: ['./products.css']
})
export class ProductsComponent implements OnInit, OnDestroy {
  products: Product[] = [];
  categories: Category[] = [];
  filtered: Product[] = [];
  searchQuery = '';
  selectedCategory = '';
  minPrice: number | null = null;
  maxPrice: number | null = null;
  message = '';
  loading = false;
  loadError = false;
  addingToCart: Set<number> = new Set();

  selectedProduct: Product | null = null;
  selectedQty = 1;
  qtyError = '';

  private subs = new Subscription();

  constructor(
    private productService: ProductService,
    private cartService: CartService,
    public auth: AuthService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {}

  ngOnInit() {
    this.loading = true;
    this.loadError = false;
    this.subs.add(
      this.productService.getAll().subscribe({
        next: p => { this.products = p.filter(x => x.isActive); this.filtered = [...this.products]; this.loading = false; this.cdr.detectChanges(); },
        error: () => { this.loading = false; this.loadError = true; this.cdr.detectChanges(); }
      })
    );
    this.subs.add(
      this.productService.getCategories().subscribe({
        next: c => { this.categories = c; this.cdr.detectChanges(); },
        error: () => {}
      })
    );
  }

  ngOnDestroy() { this.subs.unsubscribe(); }

  retry() {
    this.subs.unsubscribe();
    this.subs = new Subscription();
    this.ngOnInit();
  }

  applyFilters() {
    let result = [...this.products];
    if (this.searchQuery.trim()) result = result.filter(p => p.name.toLowerCase().includes(this.searchQuery.toLowerCase()));
    if (this.selectedCategory) result = result.filter(p => p.categoryId === +this.selectedCategory);
    if (this.minPrice != null) result = result.filter(p => p.price >= this.minPrice!);
    if (this.maxPrice != null) result = result.filter(p => p.price <= this.maxPrice!);
    this.filtered = result;
  }

  clearFilters() {
    this.searchQuery = '';
    this.selectedCategory = '';
    this.minPrice = null;
    this.maxPrice = null;
    this.filtered = [...this.products];
  }

  openProduct(product: Product) {
    if (!this.auth.isLoggedIn || this.auth.isAdmin) return;
    this.selectedProduct = product;
    this.selectedQty = 1;
    this.qtyError = '';
    this.cdr.detectChanges();
  }

  closeProduct() {
    this.selectedProduct = null;
    this.selectedQty = 1;
    this.qtyError = '';
    this.cdr.detectChanges();
  }

  decreaseQty() {
    if (this.selectedQty > 1) { this.selectedQty--; this.qtyError = ''; }
  }

  increaseQty(stock: number) {
    if (this.selectedQty < stock) { this.selectedQty++; this.qtyError = ''; }
    else { this.qtyError = `Max available stock is ${stock}`; }
  }

  validateQty(stock: number): boolean {
    if (!this.selectedQty || this.selectedQty < 1) { this.qtyError = 'Quantity must be at least 1'; return false; }
    if (this.selectedQty > stock) { this.qtyError = `Only ${stock} items available in stock`; return false; }
    this.qtyError = '';
    return true;
  }

  addToCart(product: Product) {
    if (!this.validateQty(product.stock)) { this.cdr.detectChanges(); return; }
    this.addingToCart.add(product.id);
    this.cdr.detectChanges();
    this.subs.add(
      this.cartService.addToCart(product.id, this.selectedQty).subscribe({
        next: () => {
          this.message = `${product.name} (x${this.selectedQty}) added to cart!`;
          this.addingToCart.delete(product.id);
          this.closeProduct();
          this.cdr.detectChanges();
          setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
        },
        error: () => {
          this.message = 'Failed to add to cart';
          this.addingToCart.delete(product.id);
          this.cdr.detectChanges();
          setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
        }
      })
    );
  }

  buyNow(product: Product) {
    if (!this.validateQty(product.stock)) { this.cdr.detectChanges(); return; }
    this.addingToCart.add(product.id);
    this.cdr.detectChanges();
    this.subs.add(
      this.cartService.addToCart(product.id, this.selectedQty).subscribe({
        next: () => {
          this.addingToCart.delete(product.id);
          this.closeProduct();
          this.router.navigate(['/cart']);
        },
        error: () => {
          this.message = 'Failed. Try again.';
          this.addingToCart.delete(product.id);
          this.cdr.detectChanges();
          setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
        }
      })
    );
  }

  getCategoryName(id: number): string {
    return this.categories.find(c => c.id === id)?.name || '';
  }
}
