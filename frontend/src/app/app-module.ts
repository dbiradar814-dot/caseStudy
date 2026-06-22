import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';

import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { AuthInterceptor } from './interceptors/auth.interceptor';

import { NavbarComponent } from './components/navbar/navbar';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { ProductsComponent } from './components/products/products';
import { CartComponent } from './components/cart/cart';
import { OrdersComponent } from './components/orders/orders';
import { WalletComponent } from './components/wallet/wallet';
import { AdminComponent } from './components/admin/admin';
import { ProfileComponent } from './components/profile/profile';
import { HomeComponent } from './components/home/home';

@NgModule({
  declarations: [
    App,
    NavbarComponent,
    LoginComponent,
    RegisterComponent,
    ProductsComponent,
    CartComponent,
    OrdersComponent,
    WalletComponent,
    AdminComponent,
    ProfileComponent,
    HomeComponent
  ],
  imports: [
    BrowserModule,
    FormsModule,
    HttpClientModule,
    AppRoutingModule
  ],
  providers: [
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true }
  ],
  bootstrap: [App]
})
export class AppModule { }
