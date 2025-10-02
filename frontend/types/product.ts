/**
 * TypeScript interfaces for product-related data structures
 * These interfaces match the API response models from the backend
 */

export interface Product {
  id: number
  name: string
  description: string
  price: number
  category: string
  imageUrl: string
  stockQuantity: number
  createdAt: string
  updatedAt: string
}

export interface ProductSearchRequest {
  keyword?: string
  category?: string
  minPrice?: number
  maxPrice?: number
  page: number
  pageSize: number
  sortBy?: string
  sortDirection?: string
}

export interface ProductSearchResponse {
  products: Product[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
}

export interface SearchFilters {
  keyword: string
  category: string
  minPrice: number | null
  maxPrice: number | null
  sortBy: string
  sortDirection: string
}
