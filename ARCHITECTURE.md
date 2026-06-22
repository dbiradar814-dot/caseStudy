# EShoppingZone - Full Stack Architecture

## Overview
A microservices-based e-commerce platform with Angular frontend and .NET backend services.

---

## Backend Architecture

### Microservices (All .NET 10)

| Service | Port | Purpose |
|---------|------|---------|
| **ApiGateway** | 5454 | Ocelot gateway - single entry point for frontend |
| **Profile** | 5011 | User authentication, registration, addresses |
| **Product** | 5022 | Product catalog, categories, inventory |
| **Cart** | 5239 | Shopping cart management |
| **Orders** | 5012 | Order placement, order history |
| **Wallet** | 5232 | User wallet, transactions, payments |
| **Email** | 5112 | Email notifications (internal only) |

### API Gateway Routes (Ocelot)
All frontend requests go through `http://localhost:5454`:

```
/profile/*   → Profile Service (5011)
/product/*   → Product Service (5022)
/cart/*      → Cart Service (5239)
/orders/*    → Orders Service (5012)
/wallet/*    → Wallet Service (5232)
```

### Authentication
- JWT tokens issued by Profile service
- Token stored in localStorage on frontend
- HTTP interceptor attaches token to all requests
- Blacklisted tokens checked on Profile service

### Database
Each service has its own SQL Server database (Database-per-Service pattern).

---

## Frontend Architecture (Angular 21)

### Structure
```
frontend/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   ├── login/
│   │   │   ├── register/
│   │   │   ├── products/
│   │   │   ├── cart/
│   │   │   ├── orders/
│   │   │   ├── wallet/
│   │   │   ├── admin/
│   │   │   └── navbar/
│   │   ├── services/
│   │   │   ├── auth.service.ts
│   │   │   ├── product.service.ts
│   │   │   ├── cart.service.ts
│   │   │   ├── order.service.ts
│   │   │   └── wallet.service.ts
│   │   ├── guards/
│   │   │   ├── auth.guard.ts
│   │   │   └── admin.guard.ts
│   │   ├── interceptors/
│   │   │   └── auth.interceptor.ts
│   │   └── models/
│   │       └── models.ts
│   └── environments/
│       └── environment.ts (apiUrl: http://localhost:5454)
```

### Routes
| Route | Component | Guard | Description |
|-------|-----------|-------|-------------|
| `/` | → `/products` | - | Redirect to products |
| `/login` | LoginComponent | - | User login |
| `/register` | RegisterComponent | - | User registration |
| `/products` | ProductsComponent | - | Browse products (public) |
| `/cart` | CartComponent | AuthGuard | View cart, place order |
| `/orders` | OrdersComponent | AuthGuard | Order history |
| `/wallet` | WalletComponent | AuthGuard | Wallet balance, transactions |
| `/admin` | AdminComponent | AuthGuard + AdminGuard | Manage products/categories |

### Key Features

#### Authentication Flow
1. User logs in → Profile service validates → returns JWT + user info
2. Frontend stores token in localStorage
3. AuthInterceptor attaches token to all HTTP requests
4. AuthGuard blocks unauthenticated users from protected routes
5. AdminGuard blocks non-admin users from admin panel

#### Products Page
- Browse all active products
- Filter by category, price range, search query
- Add to cart (requires login)
- Real-time stock display

#### Cart & Checkout
1. View cart items with quantities
2. Select delivery address from saved addresses
3. Place order → deducts from wallet → reduces stock → clears cart → sends email
4. Order confirmation with order ID

#### Wallet
- View balance
- Add money (credit)
- View transaction history (credit/debit)

#### Admin Panel
- Add/edit/delete products
- Manage categories
- Update stock levels
- Toggle product active status

---

## Communication Flow

### Example: Place Order

```
Angular (Cart Page)
    ↓ POST /orders/order/place { addressId: 1 }
API Gateway (5454)
    ↓ forwards to Orders Service (5012)
Orders Service
    ├→ Calls Cart Service → get cart items
    ├→ Calls Wallet Service → deduct payment
    ├→ Calls Product Service → reduce stock
    ├→ Saves order to database
    ├→ Calls Cart Service → clear cart
    └→ Calls Email Service → send confirmation
    ↓ returns { orderId, deliveryAddress }
Angular
    └→ Shows success message
```

---

## CORS Configuration

**API Gateway** allows all localhost origins (for Angular dev server):
```csharp
policy.SetIsOriginAllowed(_ => true)
      .AllowAnyHeader()
      .AllowAnyMethod()
```

Each microservice allows requests from API Gateway:
```csharp
policy.WithOrigins("http://localhost:5454")
      .AllowAnyHeader()
      .AllowAnyMethod()
```

---

## Running the Application

### Start Backend Services
```cmd
cd ApiGateway && dotnet run
cd Profile && dotnet run
cd Product && dotnet run
cd Cart && dotnet run
cd Orders && dotnet run
cd Wallet && dotnet run
cd Email && dotnet run
```

### Start Frontend
```cmd
cd frontend
npm install
npx ng serve
```

Access at: `http://localhost:4200` (or whatever port Angular picks)

---

## Key Design Decisions

1. **API Gateway Pattern** - Single entry point, simplifies frontend
2. **JWT Authentication** - Stateless, scalable
3. **HTTP Interceptor** - Automatic token attachment
4. **Route Guards** - Client-side authorization
5. **Service-to-Service HTTP** - Simple inter-service communication
6. **Blacklisted Tokens** - Logout invalidates tokens
7. **Email Service** - Async notifications without blocking
8. **Wallet-based Payment** - Simplified payment flow

---

## Future Enhancements

- Add profile management page (update user info, manage addresses)
- Implement order status tracking
- Add product reviews and ratings
- Implement pagination for products/orders
- Add image upload for products
- Implement real payment gateway integration
- Add order cancellation
- Implement admin dashboard with analytics
- Add product recommendations
- Implement search with Elasticsearch
