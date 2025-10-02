import { describe, it, expect, vi, beforeEach } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useProductStore } from '../../stores/productStore'
import type { Product, ProductSearchResponse } from '../../types/product'

/**
 * Unit tests for ProductStore
 * Tests store state management, actions, and API interactions
 */
describe('ProductStore', () => {
  beforeEach(() => {
    // Create a fresh Pinia instance for each test
    setActivePinia(createPinia())
    
    // Mock $fetch globally
    vi.mocked(global.$fetch).mockClear()
  })

  it('initializes with default state', () => {
    const store = useProductStore()
    
    expect(store.products).toEqual([])
    expect(store.categories).toEqual([])
    expect(store.loading).toBe(false)
    expect(store.error).toBeNull()
    expect(store.currentFilters.keyword).toBe('')
    expect(store.currentFilters.category).toBe('')
  })

  it('searches products successfully', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [
        {
          id: 1,
          name: 'Test Product',
          description: 'Test Description',
          price: 99.99,
          category: 'Electronics',
          imageUrl: 'https://example.com/image.jpg',
          stockQuantity: 10,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        }
      ],
      totalCount: 1,
      page: 1,
      pageSize: 12,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    await store.searchProducts(1)

    expect(store.products).toEqual(mockResponse.products)
    expect(store.searchResponse).toEqual(mockResponse)
    expect(store.loading).toBe(false)
    expect(store.error).toBeNull()
  })

  it('handles search error', async () => {
    const store = useProductStore()
    const errorMessage = 'API Error'

    vi.mocked(global.$fetch).mockRejectedValue(new Error(errorMessage))

    await store.searchProducts(1)

    expect(store.products).toEqual([])
    expect(store.error).toBe(errorMessage)
    expect(store.loading).toBe(false)
  })

  it('performs quick search', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 0,
      page: 1,
      pageSize: 12,
      totalPages: 0,
      hasNextPage: false,
      hasPreviousPage: false
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    await store.quickSearch('test keyword')

    expect(store.currentFilters.keyword).toBe('test keyword')
    expect(global.$fetch).toHaveBeenCalledWith('/products/search', expect.any(Object))
  })

  it('updates filters correctly', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 0,
      page: 1,
      pageSize: 12,
      totalPages: 0,
      hasNextPage: false,
      hasPreviousPage: false
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    const newFilters = {
      keyword: 'new keyword',
      category: 'Electronics',
      minPrice: 10,
      maxPrice: 100
    }

    await store.updateFilters(newFilters)

    expect(store.currentFilters.keyword).toBe('new keyword')
    expect(store.currentFilters.category).toBe('Electronics')
    expect(store.currentFilters.minPrice).toBe(10)
    expect(store.currentFilters.maxPrice).toBe(100)
  })

  it('clears filters correctly', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 0,
      page: 1,
      pageSize: 12,
      totalPages: 0,
      hasNextPage: false,
      hasPreviousPage: false
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    // Set some filters first using updateFilters method
    await store.updateFilters({
      keyword: 'test',
      category: 'Electronics'
    })

    await store.clearFilters()

    expect(store.currentFilters.keyword).toBe('')
    expect(store.currentFilters.category).toBe('')
    expect(store.currentFilters.minPrice).toBeNull()
    expect(store.currentFilters.maxPrice).toBeNull()
  })

  it('loads categories successfully', async () => {
    const store = useProductStore()
    const mockCategories = ['Electronics', 'Gaming', 'Office']

    vi.mocked($fetch).mockResolvedValue(mockCategories)

    await store.loadCategories()

    expect(store.categories).toEqual(mockCategories)
  })

  it('gets product by ID successfully', async () => {
    const store = useProductStore()
    const mockProduct: Product = {
      id: 1,
      name: 'Test Product',
      description: 'Test Description',
      price: 99.99,
      category: 'Electronics',
      imageUrl: 'https://example.com/image.jpg',
      stockQuantity: 10,
      createdAt: '2023-01-01T00:00:00Z',
      updatedAt: '2023-01-01T00:00:00Z'
    }

    vi.mocked($fetch).mockResolvedValue(mockProduct)

    const result = await store.getProductById(1)

    expect(result).toEqual(mockProduct)
  })

  it('returns null when product not found', async () => {
    const store = useProductStore()

    vi.mocked($fetch).mockRejectedValue(new Error('Not found'))

    const result = await store.getProductById(999)

    expect(result).toBeNull()
  })

  it('navigates to next page', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 0,
      page: 2,
      pageSize: 12,
      totalPages: 2,
      hasNextPage: false,
      hasPreviousPage: true
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    await store.nextPage()

    expect($fetch).toHaveBeenCalledWith('/products/search', expect.objectContaining({
      body: expect.objectContaining({
        page: 2
      })
    }))
  })

  it('navigates to previous page', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 0,
      page: 1,
      pageSize: 12,
      totalPages: 2,
      hasNextPage: true,
      hasPreviousPage: false
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    await store.previousPage()

    expect($fetch).toHaveBeenCalledWith('/products/search', expect.objectContaining({
      body: expect.objectContaining({
        page: 1
      })
    }))
  })

  it('goes to specific page', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 0,
      page: 3,
      pageSize: 12,
      totalPages: 5,
      hasNextPage: true,
      hasPreviousPage: true
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    await store.goToPage(3)

    expect($fetch).toHaveBeenCalledWith('/products/search', expect.objectContaining({
      body: expect.objectContaining({
        page: 3
      })
    }))
  })

  it('computes pagination properties correctly', async () => {
    const store = useProductStore()
    const mockResponse: ProductSearchResponse = {
      products: [],
      totalCount: 25,
      page: 2,
      pageSize: 12,
      totalPages: 3,
      hasNextPage: true,
      hasPreviousPage: true
    }

    vi.mocked(global.$fetch).mockResolvedValue(mockResponse)

    await store.searchProducts(2)

    expect(store.totalPages).toBe(3)
    expect(store.currentPage).toBe(2)
    expect(store.hasNextPage).toBe(true)
    expect(store.hasPreviousPage).toBe(true)
    expect(store.totalCount).toBe(25)
  })
})
