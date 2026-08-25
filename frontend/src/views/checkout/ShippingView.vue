<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useCartStore } from '../../stores/cart'
import { useCheckoutStore, SHIPPING_OPTIONS } from '../../stores/checkout'
import { formatCurrency } from '../../utils/format'

// Mirrors Checkout/Shipping.aspx: radio list from ShippingViewModel.Options.
const router = useRouter()
const cart = useCartStore()
const checkout = useCheckoutStore()

const selected = ref(checkout.shippingMethod || '')
const showError = ref(false)

onMounted(() => {
  if (!cart.lines.length) {
    router.replace('/cart')
  } else if (!checkout.hasAddress) {
    router.replace('/checkout/address')
  }
})

function submit() {
  if (!selected.value) {
    showError.value = true
    return
  }
  checkout.setShipping(selected.value)
  router.push('/checkout/payment')
}
</script>

<template>
  <div>
    <h2>Checkout &mdash; Step 2 of 3: Shipping</h2>
    <div v-if="showError" class="text-danger validation-summary">
      <p>Please choose a shipping method.</p>
    </div>

    <div class="radio">
      <label v-for="opt in SHIPPING_OPTIONS" :key="opt.method">
        <input type="radio" name="shipping" :value="opt.method" v-model="selected" />
        {{ opt.method }} ({{ formatCurrency(opt.cost) }})
      </label>
    </div>

    <div style="margin-top:15px;">
      <button class="btn btn-primary" @click="submit">Continue to Payment</button>
      <router-link to="/checkout/address" style="margin-left:8px;">&laquo; Back to address</router-link>
    </div>
  </div>
</template>
