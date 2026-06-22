import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ProductService } from '../../services/product.service';
import { Product, Category } from '../../models/models';

@Component({
  selector: 'app-admin',
  standalone: false,
  templateUrl: './admin.html',
  styleUrls: ['./admin.css']
})
export class AdminComponent implements OnInit {
  products: Product[] = [];
  categories: Category[] = [];
  activeTab: 'products' | 'categories' = 'products';
  message = '';
  error = '';
  saving = false;
  addingCategory = false;

  productForm: Partial<Product> = { name: '', description: '', price: 0, stock: 0, categoryId: 0, isActive: true };
  editingProductId: number | null = null;

  newCategoryName = '';

  constructor(private productService: ProductService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts() {
    this.productService.getAll().subscribe(p => { this.products = p; this.cdr.detectChanges(); });
  }

  loadCategories() {
    this.productService.getCategories().subscribe(c => { this.categories = c; this.cdr.detectChanges(); });
  }

  getCategoryName(id: number): string {
    return this.categories.find(c => c.id === id)?.name || '';
  }

  saveProduct() {
    if (this.saving) return;
    if (!this.productForm.name || !this.productForm.categoryId) {
      this.error = 'Name and category are required';
      this.cdr.detectChanges();
      return;
    }
    this.saving = true;
    this.error = '';
    this.message = '';
    this.cdr.detectChanges();

    if (this.editingProductId) {
      this.productService.update(this.editingProductId, this.productForm).subscribe({
        next: () => {
          this.saving = false;
          this.message = 'Product updated';
          this.resetProductForm();
          this.loadProducts();
          this.cdr.detectChanges();
          setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2500);
        },
        error: () => {
          this.saving = false;
          this.error = 'Update failed';
          this.cdr.detectChanges();
        }
      });
    } else {
      this.productService.create(this.productForm).subscribe({
        next: () => {
          this.saving = false;
          this.message = 'Product created';
          this.resetProductForm();
          this.loadProducts();
          this.cdr.detectChanges();
          setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2500);
        },
        error: () => {
          this.saving = false;
          this.error = 'Create failed';
          this.cdr.detectChanges();
        }
      });
    }
  }

  editProduct(p: Product) {
    this.editingProductId = p.id;
    this.productForm = { name: p.name, description: p.description, price: p.price, stock: p.stock, categoryId: p.categoryId, isActive: p.isActive };
  }

  deleteProduct(id: number) {
    if (!confirm('Delete this product?')) return;
    this.productService.delete(id).subscribe(() => { this.loadProducts(); this.cdr.detectChanges(); });
  }

  resetProductForm() {
    this.editingProductId = null;
    this.productForm = { name: '', description: '', price: 0, stock: 0, categoryId: 0, isActive: true };
  }

  addCategory() {
    if (this.addingCategory) return;
    if (!this.newCategoryName.trim()) return;
    this.addingCategory = true;
    this.error = '';
    this.message = '';
    this.cdr.detectChanges();

    this.productService.createCategory(this.newCategoryName).subscribe({
      next: () => {
        this.addingCategory = false;
        this.message = 'Category added';
        this.newCategoryName = '';
        this.loadCategories();
        this.cdr.detectChanges();
        setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2500);
      },
      error: (err) => {
        this.addingCategory = false;
        this.error = err.error?.message || 'Failed';
        this.cdr.detectChanges();
      }
    });
  }

  deleteCategory(id: number) {
    if (!confirm('Delete this category?')) return;
    this.productService.deleteCategory(id).subscribe({
      next: () => { this.loadCategories(); this.cdr.detectChanges(); },
      error: (err) => {
        this.error = err.error?.message || 'Cannot delete';
        this.cdr.detectChanges();
        setTimeout(() => { this.error = ''; this.cdr.detectChanges(); }, 2500);
      }
    });
  }
}
