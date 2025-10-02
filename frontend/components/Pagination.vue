<template>
  <div class="bg-white rounded-2xl shadow-lg p-6">
    <!-- Mobile pagination info -->
    <div class="flex flex-1 justify-between sm:hidden">
      <button
        :disabled="!hasPreviousPage"
        class="flex items-center px-4 py-2 text-sm font-medium text-gray-500 bg-white border border-gray-300 rounded-xl hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200"
        @click="handlePreviousPage"
      >
        ← Previous
      </button>
      <button
        :disabled="!hasNextPage"
        class="flex items-center px-4 py-2 text-sm font-medium text-gray-500 bg-white border border-gray-300 rounded-xl hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200"
        @click="handleNextPage"
      >
        Next →
      </button>
    </div>

    <!-- Desktop pagination -->
    <div class="hidden sm:flex sm:flex-1 sm:items-center sm:justify-between">
      <div class="flex items-center space-x-2">
        <div class="text-sm text-gray-700">
          Showing page
          <span class="font-semibold text-gray-900">{{ currentPage }}</span>
          of
          <span class="font-semibold text-gray-900">{{ totalPages }}</span>
        </div>
      </div>
      
      <div class="flex items-center space-x-2">
        <nav class="flex items-center space-x-1" aria-label="Pagination">
          <!-- Previous button -->
          <button
            :disabled="!hasPreviousPage"
            class="flex items-center justify-center w-10 h-10 text-gray-500 bg-white border border-gray-300 rounded-xl hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 hover:scale-105"
            @click="handlePreviousPage"
          >
            <span class="sr-only">Previous</span>
            <svg class="h-5 w-5" viewBox="0 0 20 20" fill="currentColor" aria-hidden="true">
              <path fill-rule="evenodd" d="M12.79 5.23a.75.75 0 01-.02 1.06L8.832 10l3.938 3.71a.75.75 0 11-1.04 1.08l-4.5-4.25a.75.75 0 010-1.08l4.5-4.25a.75.75 0 011.06.02z" clip-rule="evenodd" />
            </svg>
          </button>

          <!-- Page numbers -->
          <template v-for="page in visiblePages" :key="page">
            <!-- Ellipsis for gaps -->
            <span
              v-if="page === '...'"
              class="flex items-center justify-center w-10 h-10 text-gray-500"
            >
              ...
            </span>
            <!-- Page number button -->
            <button
              v-else
              :class="[
                'flex items-center justify-center w-10 h-10 text-sm font-medium rounded-xl transition-all duration-200 hover:scale-105',
                page === currentPage 
                  ? 'bg-gradient-to-r from-blue-600 to-purple-600 text-white shadow-lg' 
                  : 'text-gray-700 bg-white border border-gray-300 hover:bg-gray-50'
              ]"
              @click="handlePageClick(page as number)"
            >
              {{ page }}
            </button>
          </template>

          <!-- Next button -->
          <button
            :disabled="!hasNextPage"
            class="flex items-center justify-center w-10 h-10 text-gray-500 bg-white border border-gray-300 rounded-xl hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 hover:scale-105"
            @click="handleNextPage"
          >
            <span class="sr-only">Next</span>
            <svg class="h-5 w-5" viewBox="0 0 20 20" fill="currentColor" aria-hidden="true">
              <path fill-rule="evenodd" d="M7.21 14.77a.75.75 0 01.02-1.06L11.168 10 7.23 6.29a.75.75 0 111.04-1.08l4.5 4.25a.75.75 0 010 1.08l-4.5 4.25a.75.75 0 01-1.06-.02z" clip-rule="evenodd" />
            </svg>
          </button>
        </nav>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

// Props
interface Props {
  currentPage: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
}

const props = defineProps<Props>()

// Emits
const emit = defineEmits<{
  pageChange: [page: number]
}>()

/**
 * Computed property for visible page numbers
 * Shows up to 7 page numbers with ellipsis for gaps
 */
const visiblePages = computed(() => {
  const pages: (number | string)[] = []
  const current = props.currentPage
  const total = props.totalPages

  if (total <= 7) {
    // Show all pages if total is 7 or less
    for (let i = 1; i <= total; i++) {
      pages.push(i)
    }
  } else {
    // Always show first page
    pages.push(1)

    if (current <= 4) {
      // Show first 5 pages and ellipsis
      for (let i = 2; i <= 5; i++) {
        pages.push(i)
      }
      pages.push('...')
      pages.push(total)
    } else if (current >= total - 3) {
      // Show ellipsis and last 5 pages
      pages.push('...')
      for (let i = total - 4; i <= total; i++) {
        pages.push(i)
      }
    } else {
      // Show ellipsis, current page with neighbors, and ellipsis
      pages.push('...')
      for (let i = current - 1; i <= current + 1; i++) {
        pages.push(i)
      }
      pages.push('...')
      pages.push(total)
    }
  }

  return pages
})

/**
 * Handles page number click
 * @param page - Page number to navigate to
 */
const handlePageClick = (page: number) => {
  if (page !== props.currentPage && page >= 1 && page <= props.totalPages) {
    emit('pageChange', page)
  }
}

/**
 * Handles previous page button click
 */
const handlePreviousPage = () => {
  if (props.hasPreviousPage) {
    emit('pageChange', props.currentPage - 1)
  }
}

/**
 * Handles next page button click
 */
const handleNextPage = () => {
  if (props.hasNextPage) {
    emit('pageChange', props.currentPage + 1)
  }
}
</script>