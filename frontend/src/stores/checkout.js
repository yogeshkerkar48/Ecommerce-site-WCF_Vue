import { defineStore } from 'pinia'

// Checkout wizard state (replaces the legacy Session["Checkout"] object).
// Shipping options mirror ShippingViewModel.Options in Ecommerce.Core.
export const SHIPPING_OPTIONS = [
  { method: 'Standard', cost: 5.0 },
  { method: 'Express', cost: 15.0 }
]

export const useCheckoutStore = defineStore('checkout', {
  state: () => ({
    address: JSON.parse(localStorage.getItem('checkout_address') || 'null'),
    shippingMethod: localStorage.getItem('checkout_shipping') || ''
  }),
  getters: {
    hasAddress: (state) => !!state.address,
    hasShipping: (state) => !!state.shippingMethod,
    shippingCost: (state) => {
      const opt = SHIPPING_OPTIONS.find((o) => o.method === state.shippingMethod)
      return opt ? opt.cost : 0
    }
  },
  actions: {
    setAddress(address) {
      this.address = address
      localStorage.setItem('checkout_address', JSON.stringify(address))
    },
    setShipping(method) {
      this.shippingMethod = method
      localStorage.setItem('checkout_shipping', method)
    },
    clear() {
      this.address = null
      this.shippingMethod = ''
      localStorage.removeItem('checkout_address')
      localStorage.removeItem('checkout_shipping')
    }
  }
})
