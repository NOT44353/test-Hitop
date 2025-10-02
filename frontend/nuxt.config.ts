// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  devtools: { enabled: true },
  
  // Enable TypeScript
  typescript: {
    strict: true
  },

  // CSS Framework - Tailwind CSS
  css: ['~/assets/css/main.css'],

  // Modules
  modules: [
    '@nuxtjs/tailwindcss',
    '@pinia/nuxt'
  ],

  // Runtime config for API communication
  runtimeConfig: {
    // Private keys (only available on server-side)
    apiSecret: '123',
    
    // Public keys (exposed to client-side)
    public: {
      apiBase: process.env.NUXT_PUBLIC_API_BASE || 'https://localhost:7000/api'
    }
  },

  // Axios configuration for API communication
  axios: {
    baseURL: process.env.NUXT_PUBLIC_API_BASE || 'https://localhost:7000/api'
  },

  // App configuration
  app: {
    head: {
      title: 'Ecommerce Store',
      meta: [
        { charset: 'utf-8' },
        { name: 'viewport', content: 'width=device-width, initial-scale=1' },
        { name: 'description', content: 'A modern ecommerce store with product search functionality' }
      ],
      link: [
        { rel: 'icon', type: 'image/x-icon', href: '/favicon.ico' }
      ]
    }
  },

  // Build configuration
  build: {
    transpile: ['@nuxtjs/axios']
  },

  // Development server configuration
  devServer: {
    port: 3000,
    host: '0.0.0.0'
  }
})
