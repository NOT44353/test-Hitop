import { defineStore } from 'pinia'
import { ref, computed, readonly } from 'vue'
import type { Product, ProductSearchResponse, SearchFilters } from '~/types/product'

/**
 * Pinia store for managing product state and operations
 * Handles product search, filtering, and pagination state
 */
export const useProductStore = defineStore('product', () => {
  // State
  const products = ref<Product[]>([])
  const categories = ref<string[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)
  const currentPage = ref(1)
  const totalPages = ref(0)
  const totalCount = ref(0)
  const pageSize = ref(12)

  // Search filters
  const currentFilters = ref<SearchFilters>({
    keyword: '',
    category: '',
    minPrice: null,
    maxPrice: null,
    sortBy: 'name',
    sortDirection: 'asc'
  })

  // Computed properties
  const hasNextPage = computed(() => currentPage.value < totalPages.value)
  const hasPreviousPage = computed(() => currentPage.value > 1)
  const searchResponse = ref<ProductSearchResponse | null>(null)

  /**
   * Searches for products based on current filters
   * @param page - Page number to search (default: 1)
   */
  const searchProducts = async (page: number = 1) => {
    try {
      loading.value = true
      error.value = null

      // Note: request object is not used in mock implementation
      // const request: ProductSearchRequest = {
      //   keyword: currentFilters.value.keyword || undefined,
      //   category: currentFilters.value.category || undefined,
      //   minPrice: currentFilters.value.minPrice || undefined,
      //   maxPrice: currentFilters.value.maxPrice || undefined,
      //   page,
      //   pageSize: 12,
      //   sortBy: currentFilters.value.sortBy,
      //   sortDirection: currentFilters.value.sortDirection
      // }

      // Mock data for demonstration with reliable placeholder images
      const mockProducts: Product[] = [
        {
          id: 1,
          name: 'Wireless Bluetooth Headphones',
          description: 'High-quality wireless headphones with noise cancellation',
          price: 199.99,
          category: 'Electronics',
          imageUrl: 'https://picsum.photos/400/300?random=1',
          stockQuantity: 50,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        },
        {
          id: 2,
          name: 'Smartphone Case',
          description: 'Protective case for latest smartphone models',
          price: 29.99,
          category: 'Accessories',
          imageUrl: 'https://picsum.photos/400/300?random=2',
          stockQuantity: 100,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        },
        {
          id: 3,
          name: 'Gaming Mouse',
          description: 'High-precision gaming mouse with RGB lighting',
          price: 79.99,
          category: 'Gaming',
          imageUrl: 'https://picsum.photos/400/300?random=3',
          stockQuantity: 75,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        },
        {
          id: 4,
          name: 'Wireless Keyboard',
          description: 'Mechanical wireless keyboard for productivity',
          price: 149.99,
          category: 'Office',
          imageUrl: 'https://picsum.photos/400/300?random=4',
          stockQuantity: 30,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        },
        {
          id: 5,
          name: 'USB-C Hub',
          description: 'Multi-port USB-C hub with HDMI and USB ports',
          price: 89.99,
          category: 'Accessories',
          imageUrl: 'https://picsum.photos/400/300?random=5',
          stockQuantity: 40,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        },
        {
          id: 6,
          name: 'Bluetooth Speaker',
          description: 'Portable Bluetooth speaker with 360-degree sound',
          price: 129.99,
          category: 'Electronics',
          imageUrl: 'https://picsum.photos/400/300?random=6',
          stockQuantity: 60,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        }
      ]

      // Filter products based on search criteria
      let filteredProducts = [...mockProducts]

      // Apply keyword filter
      if (currentFilters.value.keyword) {
        const keyword = currentFilters.value.keyword.toLowerCase()
        filteredProducts = filteredProducts.filter(product =>
          product.name.toLowerCase().includes(keyword) ||
          product.description.toLowerCase().includes(keyword)
        )
      }

      // Apply category filter
      if (currentFilters.value.category) {
        filteredProducts = filteredProducts.filter(product =>
          product.category === currentFilters.value.category
        )
      }

      // Apply price range filter
      if (currentFilters.value.minPrice !== null) {
        filteredProducts = filteredProducts.filter(product =>
          product.price >= currentFilters.value.minPrice!
        )
      }
      if (currentFilters.value.maxPrice !== null) {
        filteredProducts = filteredProducts.filter(product =>
          product.price <= currentFilters.value.maxPrice!
        )
      }

      // Apply sorting
      filteredProducts.sort((a, b) => {
        let aValue: any = a[currentFilters.value.sortBy as keyof Product]
        let bValue: any = b[currentFilters.value.sortBy as keyof Product]

        if (typeof aValue === 'string') {
          aValue = aValue.toLowerCase()
          bValue = bValue.toLowerCase()
        }

        if (currentFilters.value.sortDirection === 'asc') {
          return aValue > bValue ? 1 : -1
        } else {
          return aValue < bValue ? 1 : -1
        }
      })

      // Apply pagination
      const startIndex = (page - 1) * pageSize.value
      const endIndex = startIndex + pageSize.value
      const paginatedProducts = filteredProducts.slice(startIndex, endIndex)

      // Create mock response
      const mockResponse: ProductSearchResponse = {
        products: paginatedProducts,
        totalCount: filteredProducts.length,
        page,
        pageSize: pageSize.value,
        totalPages: Math.ceil(filteredProducts.length / pageSize.value),
        hasNextPage: page < Math.ceil(filteredProducts.length / pageSize.value),
        hasPreviousPage: page > 1
      }

      searchResponse.value = mockResponse
      products.value = mockResponse.products
      totalCount.value = mockResponse.totalCount
      currentPage.value = mockResponse.page
      totalPages.value = mockResponse.totalPages

      // Simulate network delay
      await new Promise(resolve => setTimeout(resolve, 300))

    } catch (err: any) {
      console.error('Error searching products:', err)
      error.value = err.message || 'An error occurred while searching products'
    } finally {
      loading.value = false
    }
  }

  /**
   * Loads available product categories
   */
  const loadCategories = async () => {
    try {
      // Mock categories
      const mockCategories = ['Electronics', 'Accessories', 'Office', 'Gaming']
      categories.value = mockCategories
    } catch (err: any) {
      console.error('Error loading categories:', err)
    }
  }

  /**
   * Gets a specific product by ID
   * @param id - Product ID
   * @returns Product details or null if not found
   */
  const getProductById = async (id: number): Promise<Product | null> => {
    try {
      // Mock data - find product by ID
      const mockProducts: Product[] = [
        {
          id: 1,
          name: 'Wireless Bluetooth Headphones',
          description: 'High-quality wireless headphones with noise cancellation',
          price: 199.99,
          category: 'Electronics',
          imageUrl: 'https://picsum.photos/400/300?random=1',
          stockQuantity: 50,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        },
        {
          id: 2,
          name: 'Smartphone Case',
          description: 'Protective case for latest smartphone models',
          price: 29.99,
          category: 'Accessories',
          imageUrl: 'https://picsum.photos/400/300?random=2',
          stockQuantity: 100,
          createdAt: '2023-01-01T00:00:00Z',
          updatedAt: '2023-01-01T00:00:00Z'
        }
      ]
      
      const product = mockProducts.find(p => p.id === id)
      return product || null
    } catch (err: any) {
      console.error('Error getting product:', err)
      return null
    }
  }

  /**
   * Goes to the next page of results
   */
  const nextPage = async () => {
    if (hasNextPage.value) {
      await searchProducts(currentPage.value + 1)
    }
  }

  /**
   * Goes to the previous page of results
   */
  const previousPage = async () => {
    if (hasPreviousPage.value) {
      await searchProducts(currentPage.value - 1)
    }
  }

  /**
   * Goes to a specific page
   * @param page - Page number to go to
   */
  const goToPage = async (page: number) => {
    if (page >= 1 && page <= totalPages.value) {
      await searchProducts(page)
    }
  }

  /**
   * Updates search filters and triggers new search
   * @param filters - New filter values
   */
  const updateFilters = async (filters: Partial<SearchFilters>) => {
    currentFilters.value = { ...currentFilters.value, ...filters }
    await searchProducts(1)
  }

  /**
   * Performs a quick search with keyword
   * @param keyword - Search keyword
   */
  const quickSearch = async (keyword: string) => {
    await updateFilters({ keyword })
  }

  /**
   * Clears all filters and resets search
   */
  const clearFilters = async () => {
    currentFilters.value = {
      keyword: '',
      category: '',
      minPrice: null,
      maxPrice: null,
      sortBy: 'name',
      sortDirection: 'asc'
    }
    await searchProducts(1)
  }

  /**
   * Initializes the store by loading categories and performing initial search
   */
  const initialize = async () => {
    await Promise.all([
      loadCategories(),
      searchProducts(1)
    ])
  }

  return {
    // State
    products: readonly(products),
    categories: readonly(categories),
    loading: readonly(loading),
    error: readonly(error),
    currentPage: readonly(currentPage),
    totalPages: readonly(totalPages),
    totalCount: readonly(totalCount),
    currentFilters: readonly(currentFilters),
    searchResponse: readonly(searchResponse),

    // Computed
    hasNextPage,
    hasPreviousPage,

    // Actions
    searchProducts,
    loadCategories,
    getProductById,
    nextPage,
    previousPage,
    goToPage,
    updateFilters,
    quickSearch,
    clearFilters,
    initialize
  }
})