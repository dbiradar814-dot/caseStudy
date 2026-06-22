import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: false,
  templateUrl: './navbar.html',
  styleUrls: ['./navbar.css']
})
export class NavbarComponent {
  constructor(public auth: AuthService, public router: Router) {}

  get isAuthPage(): boolean {
    return this.router.url === '/login' || this.router.url === '/register';
  }

  logout() {
    this.auth.logout();
  }
}
