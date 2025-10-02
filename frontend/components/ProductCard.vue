<template>
  <div class="group bg-white rounded-2xl shadow-lg hover:shadow-2xl transition-all duration-300 transform hover:-translate-y-2 overflow-hidden">
    <div class="relative overflow-hidden">
      <img 
        :src="product.imageUrl" 
        :alt="product.name" 
        class="w-full h-64 object-cover group-hover:scale-110 transition-transform duration-300"
        @error="handleImageError"
      />
      <div class="absolute inset-0 bg-black bg-opacity-0 group-hover:bg-opacity-20 transition-all duration-300 flex items-center justify-center">
        <button 
          @click="$emit('viewDetails', product)"
          class="opacity-0 group-hover:opacity-100 transform translate-y-4 group-hover:translate-y-0 transition-all duration-300 bg-white text-gray-900 px-6 py-3 rounded-xl font-semibold hover:bg-gray-100 shadow-lg"
        >
          👁️ View Details
        </button>
      </div>
      <div class="absolute top-4 right-4">
        <span class="bg-gradient-to-r from-blue-500 to-purple-500 text-white px-3 py-1 rounded-full text-xs font-semibold">
          {{ product.category }}
        </span>
      </div>
    </div>
    
    <div class="p-6">
      <h3 class="text-xl font-bold text-gray-900 mb-2 line-clamp-2 group-hover:text-blue-600 transition-colors duration-200">
        {{ product.name }}
      </h3>
      <p class="text-gray-600 text-sm mb-4 line-clamp-3">
        {{ product.description }}
      </p>
      
      <div class="flex items-center justify-between mb-4">
        <div class="flex items-center space-x-2">
          <div class="w-2 h-2 rounded-full" :class="product.stockQuantity > 10 ? 'bg-green-500' : product.stockQuantity > 0 ? 'bg-yellow-500' : 'bg-red-500'"></div>
          <span class="text-sm font-medium" :class="product.stockQuantity > 10 ? 'text-green-600' : product.stockQuantity > 0 ? 'text-yellow-600' : 'text-red-600'">
            {{ product.stockQuantity === 0 ? 'Out of Stock' : `${product.stockQuantity} in stock` }}
          </span>
        </div>
      </div>
      
      <div class="flex items-center justify-between">
        <div class="text-3xl font-bold text-gray-900">
          ${{ product.price.toFixed(2) }}
        </div>
        <button 
          @click="$emit('addToCart', product)"
          class="bg-gradient-to-r from-blue-600 to-purple-600 text-white font-semibold px-6 py-3 rounded-xl hover:from-blue-700 hover:to-purple-700 transform hover:scale-105 transition-all duration-200 shadow-lg hover:shadow-xl disabled:opacity-50 disabled:cursor-not-allowed disabled:transform-none"
          :disabled="product.stockQuantity === 0"
        >
          <span v-if="product.stockQuantity === 0">❌ Out of Stock</span>
          <span v-else class="flex items-center space-x-2">
            <span>🛒 Add to Cart</span>
          </span>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { Product } from '~/types/product'

interface Props {
  product: Product
}

defineProps<Props>()

defineEmits<{
  addToCart: [product: Product]
  viewDetails: [product: Product]
}>()

/**
 * Handles image loading errors by setting a fallback image
 * @param event - Image error event
 */
const handleImageError = (event: Event) => {
  const img = event.target as HTMLImageElement
  img.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMzAwIiBoZWlnaHQ9IjMwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMzAwIiBoZWlnaHQ9IjMwMCIgZmlsbD0iI2Y3ZjdmNyIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LWZhbWlseT0iQXJpYWwiIGZvbnQtc2l6ZT0iMTQiIGZpbGw9IiM5OTk5OTkiIHRleHQtYW5jaG9yPSJtaWRkbGUiIGR5PSIuM2VtIj5ObyBJbWFnZTwvdGV4dD48L3N2Zz4='
}
</script>

<style scoped>
.line-clamp-2 {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.line-clamp-3 {
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>