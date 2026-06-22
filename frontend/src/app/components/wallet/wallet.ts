import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { WalletService } from '../../services/wallet.service';
import { WalletTransaction } from '../../models/models';

@Component({
  selector: 'app-wallet',
  standalone: false,
  templateUrl: './wallet.html',
  styleUrls: ['./wallet.css']
})
export class WalletComponent implements OnInit {
  balance: number | null = null;
  transactions: WalletTransaction[] = [];
  creditAmount: number | null = null;
  message = '';
  error = '';

  constructor(private walletService: WalletService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.loadBalance();
    this.loadTransactions();
  }

  loadBalance() {
    this.walletService.getBalance().subscribe({
      next: res => { this.balance = res.balance; this.cdr.detectChanges(); },
      error: () => this.createWallet()
    });
  }

  createWallet() {
    this.walletService.createWallet().subscribe(res => { this.balance = res.balance; this.cdr.detectChanges(); });
  }

  loadTransactions() {
    this.walletService.getTransactions().subscribe(t => { this.transactions = t; this.cdr.detectChanges(); });
  }

  addMoney() {
    if (!this.creditAmount || this.creditAmount <= 0) { this.error = 'Enter a valid amount'; return; }
    this.walletService.credit(this.creditAmount).subscribe({
      next: res => {
        this.balance = res.balance;
        this.message = `₹${this.creditAmount} added!`;
        this.creditAmount = null;
        this.cdr.detectChanges();
        this.loadTransactions();
        setTimeout(() => { this.message = ''; this.cdr.detectChanges(); }, 2000);
      },
      error: () => { this.error = 'Failed to add money'; this.cdr.detectChanges(); }
    });
  }
}
