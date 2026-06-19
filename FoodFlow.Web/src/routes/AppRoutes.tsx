import { Navigate, Route, Routes } from 'react-router-dom'
import { useSession } from '../auth/useSession'
import { ProtectedLayout } from '../layouts/ProtectedLayout'
import { CategoriesPage } from '../pages/CategoriesPage'
import { CreateOrderPage } from '../pages/CreateOrderPage'
import { DashboardPage } from '../pages/DashboardPage'
import { IntegrationsPage } from '../pages/IntegrationsPage'
import { KitchenPage } from '../pages/KitchenPage'
import { LoginPage } from '../pages/LoginPage'
import { OrderDetailPage } from '../pages/OrderDetailPage'
import { OrdersPage } from '../pages/OrdersPage'
import { ProductsPage } from '../pages/ProductsPage'
import { RegisterCompanyPage } from '../pages/RegisterCompanyPage'
import { StockPage } from '../pages/StockPage'

export function AppRoutes() {
  const { token } = useSession()

  return (
    <Routes>
      <Route path="/login" element={token ? <Navigate to="/" replace /> : <LoginPage />} />
      <Route path="/register" element={token ? <Navigate to="/" replace /> : <RegisterCompanyPage />} />
      <Route element={<ProtectedLayout />}>
        <Route index element={<DashboardPage />} />
        <Route path="products" element={<ProductsPage />} />
        <Route path="categories" element={<CategoriesPage />} />
        <Route path="orders" element={<OrdersPage />} />
        <Route path="orders/new" element={<CreateOrderPage />} />
        <Route path="orders/:id" element={<OrderDetailPage />} />
        <Route path="kitchen" element={<KitchenPage />} />
        <Route path="stock" element={<StockPage />} />
        <Route path="integrations" element={<IntegrationsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
