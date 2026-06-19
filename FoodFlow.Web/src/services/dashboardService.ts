import { api } from '../api/client'
import type { DashboardSummaryResponse, SalesByPeriodResponse, TopProductResponse } from '../types'

export const dashboardService = {
  summary() {
    return api.get<DashboardSummaryResponse>('/api/dashboard/summary').then((response) => response.data)
  },
  salesByPeriod() {
    return api.get<SalesByPeriodResponse[]>('/api/dashboard/sales-by-period').then((response) => response.data)
  },
  topProducts() {
    return api.get<TopProductResponse[]>('/api/dashboard/top-products').then((response) => response.data)
  },
}
