import { defineStore } from 'pinia'
import { formatCurrency } from '../utils/format'

// Client-side cart (replaces the legacy InProc session cart). Lines are
// persisted in localStorage; the server recomputes totals at checkout.
export const useCartStore = defineStore('cart', {
  state: () => ({
    lines: JSON.parse(localStorage.getItem('cart_lines') || '[]')
  }),
  getters: {
    totalQuantity: (state) => state.lines.reduce((sum, l) => sum + l.quantity, 0),
    totalPrice: (state) => state.lines.reduce((sum, l) => sum + l.price * l.quantity, 0),
    totalPriceFormatted() {
      return formatCurrency(this.totalPrice)
    }
  },
  actions: {
    persist() {
      localStorage.setItem('cart_lines', JSON.stringify(this.lines))
    },
    add(product, quantity = 1) {
      const line = this.lines.find((l) => l.productId === product.id)
      if (line) {
        line.quantity += quantity
      } else {
        this.lines.push({
          productId: product.id,
          name: product.name,
          price: product.price,
          thumbnailUrl: product.thumbnailUrl || null,
          quantity
        })
      }
      this.persist()
    },
    updateQuantity(productId, quantity) {
      if (quantity <= 0) return this.remove(productId)
      const line = this.lines.find((l) => l.productId === productId)
      if (line) {
        line.quantity = quantity
        this.persist()
      }
    },
    remove(productId) {
      this.lines = this.lines.filter((l) => l.productId !== productId)
      this.persist()
    },
    clear() {
      this.lines = []
      this.persist()
    }
  }
})
