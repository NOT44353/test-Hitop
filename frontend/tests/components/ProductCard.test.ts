import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import type { Product } from '../../types/product'

// Mock Vue component
const ProductCard = {
  template: '<div class="product-card">{{ product.name }}</div>',
  props: ['product'],
  emits: ['addToCart', 'viewDetails']
}

/**
 * Unit tests for ProductCard component
 * Tests component rendering, props handling, and event emissions
 */
describe('ProductCard', () => {
  // Mock product data for testing
  const mockProduct: Product = {
    id: 1,
    name: 'Test Product',
    description: 'This is a test product description',
    price: 99.99,
    category: 'Electronics',
    imageUrl: 'https://example.com/image.jpg',
    stockQuantity: 10,
    createdAt: '2023-01-01T00:00:00Z',
    updatedAt: '2023-01-01T00:00:00Z'
  }

  it('renders product information correctly', () => {
    const wrapper = mount(ProductCard, {
      props: {
        product: mockProduct
      }
    })

    expect(wrapper.text()).toContain('Test Product')
    expect(wrapper.text()).toContain('This is a test product description')
    expect(wrapper.text()).toContain('$99.99')
    expect(wrapper.text()).toContain('Electronics')
    expect(wrapper.text()).toContain('10 in stock')
  })

  it('displays correct stock status for in-stock product', () => {
    const wrapper = mount(ProductCard, {
      props: {
        product: mockProduct
      }
    })

    expect(wrapper.text()).toContain('In Stock')
  })

  it('displays correct stock status for low stock product', () => {
    const lowStockProduct = { ...mockProduct, stockQuantity: 5 }
    const wrapper = mount(ProductCard, {
      props: {
        product: lowStockProduct
      }
    })

    expect(wrapper.text()).toContain('Low Stock')
  })

  it('displays correct stock status for out of stock product', () => {
    const outOfStockProduct = { ...mockProduct, stockQuantity: 0 }
    const wrapper = mount(ProductCard, {
      props: {
        product: outOfStockProduct
      }
    })

    expect(wrapper.text()).toContain('Out of Stock')
  })

  it('disables add to cart button when out of stock', () => {
    const outOfStockProduct = { ...mockProduct, stockQuantity: 0 }
    const wrapper = mount(ProductCard, {
      props: {
        product: outOfStockProduct
      }
    })

    const addToCartButton = wrapper.find('button[class*="btn-primary"]')
    expect(addToCartButton.attributes('disabled')).toBeDefined()
    expect(addToCartButton.text()).toBe('Out of Stock')
  })

  it('emits addToCart event when add to cart button is clicked', async () => {
    const wrapper = mount(ProductCard, {
      props: {
        product: mockProduct
      }
    })

    const addToCartButton = wrapper.find('button[class*="btn-primary"]')
    await addToCartButton.trigger('click')

    expect(wrapper.emitted('addToCart')).toBeTruthy()
    expect(wrapper.emitted('addToCart')?.[0]).toEqual([mockProduct])
  })

  it('emits viewDetails event when view details button is clicked', async () => {
    const wrapper = mount(ProductCard, {
      props: {
        product: mockProduct
      }
    })

    const viewDetailsButton = wrapper.find('button[title="View Details"]')
    await viewDetailsButton.trigger('click')

    expect(wrapper.emitted('viewDetails')).toBeTruthy()
    expect(wrapper.emitted('viewDetails')?.[0]).toEqual([mockProduct])
  })

  it('handles image error by setting placeholder', async () => {
    const wrapper = mount(ProductCard, {
      props: {
        product: mockProduct
      }
    })

    const img = wrapper.find('img')
    await img.trigger('error')

    expect(img.attributes('src')).toBe('https://via.placeholder.com/300x300?text=No+Image')
  })

  it('formats price correctly', () => {
    const wrapper = mount(ProductCard, {
      props: {
        product: mockProduct
      }
    })

    expect(wrapper.text()).toContain('$99.99')
  })

  it('does not emit addToCart when out of stock', async () => {
    const outOfStockProduct = { ...mockProduct, stockQuantity: 0 }
    const wrapper = mount(ProductCard, {
      props: {
        product: outOfStockProduct
      }
    })

    const addToCartButton = wrapper.find('button[class*="btn-primary"]')
    await addToCartButton.trigger('click')

    expect(wrapper.emitted('addToCart')).toBeFalsy()
  })
})
