import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/models';

@Component({
  selector: 'app-orders',
  standalone: false,
  templateUrl: './orders.html',
  styleUrls: ['./orders.css']
})
export class OrdersComponent implements OnInit {
  orders: Order[] = [];
  loading = false;
  expandedOrderId: number | null = null;

  constructor(private orderService: OrderService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.loading = true;
    this.cdr.detectChanges();
    this.orderService.getMyOrders().subscribe({
      next: orders => { this.orders = orders; this.loading = false; this.cdr.detectChanges(); },
      error: () => { this.loading = false; this.cdr.detectChanges(); }
    });
  }

  toggle(id: number) {
    this.expandedOrderId = this.expandedOrderId === id ? null : id;
  }

  getTotal(order: Order): number {
    return order.items.reduce((s, i) => s + i.price * i.quantity, 0);
  }
}
