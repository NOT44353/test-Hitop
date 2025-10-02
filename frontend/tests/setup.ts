import { vi } from 'vitest'

// Mock Nuxt composables
vi.mock('#app', () => ({
  useRuntimeConfig: () => ({
    public: {
      apiBase: 'https://localhost:7000/api'
    }
  })
}))

// Mock $fetch
global.$fetch = vi.fn()

// Mock useRuntimeConfig
global.useRuntimeConfig = vi.fn(() => ({
  public: {
    apiBase: 'https://localhost:7000/api'
  }
}))

// Mock console methods to reduce noise in tests
global.console = {
  ...console,
  log: vi.fn(),
  debug: vi.fn(),
  info: vi.fn(),
  warn: vi.fn(),
  error: vi.fn()
}

// Declare global types
declare global {
  var $fetch: any
  var useRuntimeConfig: any
}
