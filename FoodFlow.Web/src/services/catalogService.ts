import { api } from '../api/client'
import type { CategoryRequest, CategoryResponse, ProductRequest, ProductResponse } from '../types'

export const categoryService = {
  list() {
    return api.get<CategoryResponse[]>('/api/categories').then((response) => response.data)
  },
  create(request: CategoryRequest) {
    return api.post<CategoryResponse>('/api/categories', request).then((response) => response.data)
  },
  delete(id: string) {
    return api.delete<void>(`/api/categories/${id}`).then((response) => response.data)
  },
}

export const productService = {
  list() {
    return api.get<ProductResponse[]>('/api/products').then((response) => response.data)
  },
  create(request: ProductRequest) {
    return api.post<ProductResponse>('/api/products', request).then((response) => response.data)
  },
  setAvailability(id: string, isAvailable: boolean) {
    return api.patch<ProductResponse>(`/api/products/${id}/availability`, { isAvailable }).then((response) => response.data)
  },
  delete(id: string) {
    return api.delete<void>(`/api/products/${id}`).then((response) => response.data)
  },
}
