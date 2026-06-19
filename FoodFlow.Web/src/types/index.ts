export type UserRole = 'Admin' | 'Manager' | 'Cashier' | 'Kitchen' | 'Delivery'
export type OrderOrigin = 'Counter' | 'Delivery' | 'Pickup' | 'WhatsApp' | 'Ifood' | 'Marketplace'
export type OrderStatus =
  | 'Received'
  | 'Accepted'
  | 'InPreparation'
  | 'Ready'
  | 'OutForDelivery'
  | 'Delivered'
  | 'Cancelled'
export type PaymentMethod =
  | 'Cash'
  | 'Pix'
  | 'CreditCard'
  | 'DebitCard'
  | 'MealVoucher'
  | 'Online'
  | 'Marketplace'
export type PaymentStatus = 'Pending' | 'Paid' | 'Refunded' | 'Cancelled'
export type StockMovementType = 'In' | 'Out' | 'Adjustment'

export interface CompanyResponse {
  id: string
  name: string
  document: string
  phone?: string
  email: string
  createdAt: string
  isActive: boolean
}

export interface UserResponse {
  id: string
  companyId: string
  name: string
  email: string
  role: UserRole
  isActive: boolean
  createdAt: string
}

export interface RegisterCompanyRequest {
  name: string
  document: string
  phone?: string
  email: string
  adminName: string
  adminEmail: string
  adminPassword: string
}

export interface LoginRequest {
  email: string
  password: string
}

export interface AuthResponse {
  accessToken: string
  expiresAt: string
  user: UserResponse
  company: CompanyResponse
}

export interface MeResponse {
  user: UserResponse
  company: CompanyResponse
}

export interface CategoryRequest {
  name: string
  description?: string
  isActive: boolean
  displayOrder: number
}

export interface CategoryResponse extends CategoryRequest {
  id: string
  companyId: string
}

export interface ProductRequest {
  categoryId: string
  name: string
  description?: string
  price: number
  preparationTimeInMinutes: number
  isAvailable: boolean
  imageUrl?: string
}

export interface ProductResponse extends ProductRequest {
  id: string
  companyId: string
  categoryName?: string
  createdAt: string
  updatedAt?: string
}

export interface CustomerResponse {
  id: string
  companyId: string
  name: string
  phone: string
  email?: string
  createdAt: string
}

export interface OrderItemAdditionalResponse {
  id: string
  additionalItemId: string
  name: string
  price: number
  quantity: number
  total: number
}

export interface OrderItemResponse {
  id: string
  productId: string
  productName: string
  quantity: number
  unitPrice: number
  total: number
  notes?: string
  additionals: OrderItemAdditionalResponse[]
}

export interface PaymentResponse {
  id: string
  method: PaymentMethod
  status: PaymentStatus
  amount: number
  paidAt?: string
}

export interface CreateOrderItemRequest {
  productId: string
  quantity: number
  notes?: string
  additionals: { additionalItemId: string; quantity: number }[]
}

export interface CreateOrderRequest {
  customerId?: string | null
  origin: OrderOrigin
  discount: number
  deliveryFee: number
  notes?: string
  items: CreateOrderItemRequest[]
}

export interface OrderResponse {
  id: string
  companyId: string
  customerId?: string
  customerName?: string
  orderNumber: string
  origin: OrderOrigin
  status: OrderStatus
  paymentStatus: PaymentStatus
  subtotal: number
  discount: number
  deliveryFee: number
  total: number
  notes?: string
  createdAt: string
  updatedAt?: string
  items: OrderItemResponse[]
  payments: PaymentResponse[]
}

export interface AddPaymentRequest {
  method: PaymentMethod
  amount: number
}

export interface StockItemRequest {
  name: string
  unit: string
  currentQuantity: number
  minimumQuantity: number
  isActive: boolean
}

export interface StockItemResponse extends StockItemRequest {
  id: string
  companyId: string
}

export interface DashboardSummaryResponse {
  revenueToday: number
  ordersToday: number
  openOrders: number
  lowStockItems: number
  averageTicket: number
}

export interface SalesByPeriodResponse {
  date: string
  total: number
  orders: number
}

export interface TopProductResponse {
  productId: string
  productName: string
  quantity: number
  total: number
}

export interface IntegrationLogResponse {
  id: string
  companyId: string
  level: string
  message: string
  details?: string
  createdAt: string
}
