export interface Address {
  addressId: number;
  street: string;
  city: string;
  state: string;
  country: string;
  pincode: string;
}

export interface User {
  id: number;
  username: string;
  email: string;
  roleId: number;
  roleName: string;
  phone?: string;
  addresses?: Address[];
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegistrationDto {
  username: string;
  email: string;
  password: string;
  phone: string;
  addresses: Omit<Address, 'addressId'>[];
}

export interface Product {
  id: number;
  name: string;
  description: string;
  categoryId: number;
  price: number;
  stock: number;
  isActive: boolean;
}

export interface Category {
  id: number;
  name: string;
}

export interface CartItem {
  itemId: number;
  productId: number;
  productName: string;
  quantity: number;
  price: number;
}

export interface Order {
  id: number;
  userId: number;
  customerName: string;
  deliveryAddress: string;
  createdAt: string;
  items: OrderItem[];
}

export interface OrderItem {
  productName: string;
  quantity: number;
  price: number;
}

export interface WalletTransaction {
  id: number;
  type: string;
  amount: number;
  occurredAtUtc: string;
}
