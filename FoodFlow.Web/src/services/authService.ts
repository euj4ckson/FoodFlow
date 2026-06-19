import { api } from '../api/client'
import type { AuthResponse, LoginRequest, MeResponse, RegisterCompanyRequest } from '../types'

export const authService = {
  login(request: LoginRequest) {
    return api.post<AuthResponse>('/api/auth/login', request).then((response) => response.data)
  },
  registerCompany(request: RegisterCompanyRequest) {
    return api.post<AuthResponse>('/api/auth/register-company', request).then((response) => response.data)
  },
  me() {
    return api.get<MeResponse>('/api/auth/me').then((response) => response.data)
  },
}
