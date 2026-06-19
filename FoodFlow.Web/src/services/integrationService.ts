import { api } from '../api/client'
import type { IntegrationLogResponse } from '../types'

export const integrationService = {
  generateFakeOrder() {
    return api.post('/api/integrations/fake-order').then((response) => response.data)
  },
  syncMarketplace() {
    return api.post('/api/integrations/sync').then((response) => response.data)
  },
  logs() {
    return api.get<IntegrationLogResponse[]>('/api/integrations/logs').then((response) => response.data)
  },
}
