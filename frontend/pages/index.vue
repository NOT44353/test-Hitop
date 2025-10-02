<template>
  <div class="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
    <!-- Header Section -->
    <header class="bg-white shadow-lg border-b border-gray-200">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex justify-between items-center py-8">
          <div class="flex items-center space-x-4">
            <div class="w-12 h-12 bg-gradient-to-r from-blue-600 to-purple-600 rounded-xl flex items-center justify-center">
              <svg class="w-8 h-8 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z"></path>
              </svg>
            </div>
            <div>
              <h1 class="text-3xl font-bold bg-gradient-to-r from-gray-900 to-gray-700 bg-clip-text text-transparent">
                Ecommerce Store
              </h1>
              <p class="text-sm text-gray-500 mt-1">Discover amazing products</p>
            </div>
          </div>
          <div class="flex items-center space-x-6">
            <div class="text-center">
              <div class="text-2xl font-bold text-gray-900">{{ totalCount }}</div>
              <div class="text-sm text-gray-500">Products Found</div>
            </div>
            <div class="w-px h-8 bg-gray-300"></div>
            <div class="text-center">
              <div class="text-2xl font-bold text-blue-600">{{ categories.length }}</div>
              <div class="text-sm text-gray-500">Categories</div>
            </div>
          </div>
        </div>
      </div>
    </header>

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div class="flex flex-col lg:flex-row gap-8">
        <!-- Sidebar Filters -->
        <aside class="lg:w-1/4">
          <div class="bg-white rounded-2xl shadow-lg p-6 sticky top-8">
            <div class="flex items-center space-x-3 mb-6">
              <div class="w-8 h-8 bg-gradient-to-r from-blue-500 to-purple-500 rounded-lg flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z"></path>
                </svg>
              </div>
              <h3 class="text-xl font-bold text-gray-900">Search & Filters</h3>
            </div>
            
            <!-- Search Input -->
            <div class="mb-6">
              <label for="search" class="block text-sm font-semibold text-gray-700 mb-3">
                🔍 Search Products
              </label>
              <div class="relative">
                <input
                  id="search"
                  v-model="searchKeyword"
                  type="text"
                  placeholder="Enter product name..."
                  class="w-full px-4 py-3 pl-12 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 bg-gray-50 focus:bg-white"
                  @keyup.enter="handleSearch"
                />
                <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                  <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"></path>
                  </svg>
                </div>
              </div>
              <button
                @click="handleSearch"
                class="mt-3 w-full bg-gradient-to-r from-blue-600 to-purple-600 text-white font-semibold py-3 px-4 rounded-xl hover:from-blue-700 hover:to-purple-700 transform hover:scale-105 transition-all duration-200 shadow-lg hover:shadow-xl disabled:opacity-50 disabled:cursor-not-allowed disabled:transform-none"
                :disabled="loading"
              >
                <span v-if="loading" class="flex items-center justify-center">
                  <svg class="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                    <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                    <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                  </svg>
                  Searching...
                </span>
                <span v-else>Search Products</span>
              </button>
            </div>

            <!-- Category Filter -->
            <div class="mb-6">
              <label for="category" class="block text-sm font-semibold text-gray-700 mb-3">
                📂 Category
              </label>
              <select
                id="category"
                v-model="selectedCategory"
                class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 bg-gray-50 focus:bg-white appearance-none cursor-pointer"
                @change="handleFilterChange"
              >
                <option value="">All Categories</option>
                <option
                  v-for="category in categories"
                  :key="category"
                  :value="category"
                >
                  {{ category }}
                </option>
              </select>
            </div>

            <!-- Price Range Filter -->
            <div class="mb-6">
              <label class="block text-sm font-semibold text-gray-700 mb-3">
                💰 Price Range
              </label>
              <div class="grid grid-cols-2 gap-3">
                <div class="relative">
                  <input
                    v-model.number="minPrice"
                    type="number"
                    placeholder="Min"
                    class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 bg-gray-50 focus:bg-white"
                    @change="handleFilterChange"
                  />
                  <div class="absolute inset-y-0 right-0 pr-3 flex items-center pointer-events-none">
                    <span class="text-gray-400 text-sm">$</span>
                  </div>
                </div>
                <div class="relative">
                  <input
                    v-model.number="maxPrice"
                    type="number"
                    placeholder="Max"
                    class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 bg-gray-50 focus:bg-white"
                    @change="handleFilterChange"
                  />
                  <div class="absolute inset-y-0 right-0 pr-3 flex items-center pointer-events-none">
                    <span class="text-gray-400 text-sm">$</span>
                  </div>
                </div>
              </div>
            </div>

            <!-- Sort Options -->
            <div class="mb-6">
              <label for="sortBy" class="block text-sm font-semibold text-gray-700 mb-3">
                🔄 Sort By
              </label>
              <div class="space-y-3">
                <select
                  id="sortBy"
                  v-model="sortBy"
                  class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 bg-gray-50 focus:bg-white appearance-none cursor-pointer"
                  @change="handleFilterChange"
                >
                  <option value="name">Name</option>
                  <option value="price">Price</option>
                  <option value="createdat">Date Added</option>
                </select>
                <select
                  v-model="sortDirection"
                  class="w-full px-4 py-3 border border-gray-300 rounded-xl focus:ring-2 focus:ring-blue-500 focus:border-transparent transition-all duration-200 bg-gray-50 focus:bg-white appearance-none cursor-pointer"
                  @change="handleFilterChange"
                >
                  <option value="asc">Ascending</option>
                  <option value="desc">Descending</option>
                </select>
              </div>
            </div>

            <!-- Clear Filters -->
            <button
              @click="handleClearFilters"
              class="w-full bg-gradient-to-r from-gray-500 to-gray-600 text-white font-semibold py-3 px-4 rounded-xl hover:from-gray-600 hover:to-gray-700 transform hover:scale-105 transition-all duration-200 shadow-lg hover:shadow-xl"
            >
              🗑️ Clear All Filters
            </button>
          </div>
        </aside>

        <!-- Main Content -->
        <main class="lg:w-3/4">

          <!-- Loading State -->
          <div v-if="loading" class="flex flex-col justify-center items-center py-20">
            <div class="relative">
              <div class="w-16 h-16 border-4 border-blue-200 border-t-blue-600 rounded-full animate-spin"></div>
              <div class="absolute inset-0 flex items-center justify-center">
                <svg class="w-8 h-8 text-blue-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"></path>
                </svg>
              </div>
            </div>
            <p class="mt-4 text-lg font-medium text-gray-700">Searching products...</p>
            <p class="text-sm text-gray-500">Please wait while we find the best products for you</p>
          </div>

          <!-- Error State -->
          <div v-else-if="error" class="bg-red-50 border border-red-200 rounded-2xl p-6 mb-6">
            <div class="flex items-start">
              <div class="flex-shrink-0">
                <svg class="h-6 w-6 text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path>
                </svg>
              </div>
              <div class="ml-3">
                <h3 class="text-lg font-semibold text-red-800">Oops! Something went wrong</h3>
                <div class="mt-2 text-sm text-red-700">
                  <p>{{ error }}</p>
                </div>
                <div class="mt-4">
                  <button 
                    @click="productStore.initialize()" 
                    class="bg-red-600 text-white px-4 py-2 rounded-lg hover:bg-red-700 transition-colors duration-200"
                  >
                    Try Again
                  </button>
                </div>
              </div>
            </div>
          </div>

          <!-- Products Grid -->
          <div v-else-if="products.length > 0" class="space-y-6">
            <div class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-6">
              <ProductCard
                v-for="product in products"
                :key="product.id"
                :product="product"
              />
            </div>

            <!-- Pagination -->
            <Pagination
              :current-page="currentPage"
              :total-pages="totalPages"
              :has-next-page="hasNextPage"
              :has-previous-page="hasPreviousPage"
              @page-change="handlePageChange"
            />
          </div>

          <!-- Empty State -->
          <div v-else class="text-center py-20">
            <div class="relative">
              <div class="w-24 h-24 bg-gradient-to-r from-gray-100 to-gray-200 rounded-full flex items-center justify-center mx-auto mb-6">
                <svg class="w-12 h-12 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                </svg>
              </div>
            </div>
            <h3 class="text-2xl font-bold text-gray-900 mb-3">No products found</h3>
            <p class="text-gray-500 mb-8 max-w-md mx-auto">
              We couldn't find any products matching your search criteria. Try adjusting your filters or search terms.
            </p>
            <div class="space-x-4">
              <button 
                @click="productStore.initialize()" 
                class="bg-gradient-to-r from-blue-600 to-purple-600 text-white font-semibold px-8 py-3 rounded-xl hover:from-blue-700 hover:to-purple-700 transform hover:scale-105 transition-all duration-200 shadow-lg hover:shadow-xl"
              >
                🔄 Reload Products
              </button>
              <button 
                @click="handleClearFilters" 
                class="bg-gray-500 text-white font-semibold px-8 py-3 rounded-xl hover:bg-gray-600 transform hover:scale-105 transition-all duration-200 shadow-lg hover:shadow-xl"
              >
                🗑️ Clear Filters
              </button>
            </div>
          </div>
        </main>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import { useProductStore } from '~/stores/productStore'
import ProductCard from '~/components/ProductCard.vue'
import Pagination from '~/components/Pagination.vue'

// Use the product store
const productStore = useProductStore()

// Reactive refs for form inputs
const searchKeyword = ref('')
const selectedCategory = ref('')
const minPrice = ref<number | null>(null)
const maxPrice = ref<number | null>(null)
const sortBy = ref('name')
const sortDirection = ref('asc')

// Computed properties from store
const { products, categories, loading, error, currentPage, totalPages, hasNextPage, hasPreviousPage, totalCount } = storeToRefs(productStore)

/**
 * Handles search form submission
 */
const handleSearch = async () => {
  await productStore.quickSearch(searchKeyword.value)
}

/**
 * Handles filter changes and triggers new search
 */
const handleFilterChange = async () => {
  await productStore.updateFilters({
    keyword: searchKeyword.value,
    category: selectedCategory.value,
    minPrice: minPrice.value,
    maxPrice: maxPrice.value,
    sortBy: sortBy.value,
    sortDirection: sortDirection.value
  })
}

/**
 * Clears all filters and resets search
 */
const handleClearFilters = async () => {
  searchKeyword.value = ''
  selectedCategory.value = ''
  minPrice.value = null
  maxPrice.value = null
  sortBy.value = 'name'
  sortDirection.value = 'asc'
  await productStore.clearFilters()
}

/**
 * Handles pagination page changes
 */
const handlePageChange = async (page: number) => {
  await productStore.goToPage(page)
}

// Watch for changes in store filters and update local refs
watch(() => productStore.currentFilters, (newFilters) => {
  searchKeyword.value = newFilters.keyword
  selectedCategory.value = newFilters.category
  minPrice.value = newFilters.minPrice
  maxPrice.value = newFilters.maxPrice
  sortBy.value = newFilters.sortBy
  sortDirection.value = newFilters.sortDirection
}, { deep: true })

// Initialize the store when component mounts
onMounted(async () => {
  console.log('Initializing store...')
  try {
    await productStore.initialize()
    console.log('Store initialized successfully')
    console.log('Products:', productStore.products)
    console.log('Categories:', productStore.categories)
  } catch (error) {
    console.error('Error initializing store:', error)
  }
})
</script>
