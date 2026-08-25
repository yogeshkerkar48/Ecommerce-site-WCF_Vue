<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import api from '../../services/api'
import { useCartStore } from '../../stores/cart'
import { useCheckoutStore } from '../../stores/checkout'
import { useAuthStore } from '../../stores/auth'
import { formatCurrency } from '../../utils/format'

// Mirrors Checkout/Payment.aspx: totals well, card fields with the legacy
// validators, order completion, cart/wizard cleanup, confirmation redirect.
const route = useRoute()
const router = useRouter()
const cart = useCartStore()
const checkout = useCheckoutStore()
const auth = useAuthStore()

const cardName = ref('')
const cardNumber = ref('')
const expiry = ref('')
const cvv = ref('')
const errors = reactive({})
const submitted = ref(false)
const serverError = ref('')
const placing = ref(false)

onMounted(() => {
  if (!cart.lines.length) {
    router.replace('/cart')
  } else if (!checkout.hasAddress) {
    router.replace('/checkout/address')
  } else if (!checkout.hasShipping) {
    router.replace('/checkout/shipping')
  }
})

// A card is valid through the last day of its expiry month: expired once
// the expiry month starts before the current month (MM/YY format).
function isCardExpired(value) {
  const m = value.match(/^(0[1-9]|1[0-2])\/(\d{2})$/)
  if (!m) return false // format checked separately
  const expiryMonthStart = new Date(2000 + parseInt(m[2], 10), parseInt(m[1], 10) - 1, 1)
  const now = new Date()
  const currentMonthStart = new Date(now.getFullYear(), now.getMonth(), 1)
  return expiryMonthStart < currentMonthStart
}

function validate() {
  errors.cardName = cardName.value.trim() === '' ? 'The Name on card field is required.' : ''
  errors.cardNumber = cardNumber.value.trim() === ''
    ? 'The Card number field is required.'
    : (!/^\d{13,19}$/.test(cardNumber.value.trim()) ? 'Enter a valid card number.' : '')
  const expiryTrimmed = expiry.value.trim()
  errors.expiry = expiryTrimmed === ''
    ? 'The Expiry field is required.'
    : (!/^(0[1-9]|1[0-2])\/\d{2}$/.test(expiryTrimmed)
        ? 'Use MM/YY'
        : (isCardExpired(expiryTrimmed) ? 'The card has expired.' : ''))
  errors.cvv = cvv.value.trim() === ''
    ? 'The CVV field is required.'
    : (!/^\d{3,4}$/.test(cvv.value.trim()) ? '3-4 digits' : '')
  return Object.values(errors).every((e) => !e)
}

async function placeOrder() {
  serverError.value = ''
  submitted.value = true
  if (!validate()) return
  placing.value = true
  try {
    const res = await api.post('/Services/CheckoutService.svc/complete', {
      address: checkout.address,
      shippingMethod: checkout.shippingMethod,
      lines: cart.lines.map((l) => ({ productId: l.productId, quantity: l.quantity })),
      cardName: cardName.value.trim(),
      cardNumber: cardNumber.value.trim(),
      expiry: expiry.value.trim(),
      cvv: cvv.value.trim()
    })
    const { orderId, total } = res.data
    cart.clear()
    checkout.clear()
    router.push({ path: '/confirmation', query: { orderId, total } })
  } catch (e) {
    if (e.response && e.response.status === 401) {
      // Token missing/expired (e.g. backend recycled): require login again.
      // Cart and wizard state survive, so the user resumes right here.
      auth.clear()
      router.push({ path: '/login', query: { redirect: route.fullPath } })
      return
    }
    serverError.value = (e.response && e.response.data && e.response.data.error) || 'Could not place the order.'
    placing.value = false
  }
}
</script>

<template>
  <div>
    <h2>Checkout &mdash; Step 3 of 3: Payment</h2>

    <div class="well">
      Cart: <strong>{{ cart.totalPriceFormatted }}</strong> +
      Shipping: <strong>{{ formatCurrency(checkout.shippingCost) }}</strong> =
      Total: <strong>{{ formatCurrency(cart.totalPrice + checkout.shippingCost) }}</strong>
    </div>

    <p v-if="serverError" class="text-danger">{{ serverError }}</p>
    <div v-if="submitted && Object.values(errors).some(Boolean)" class="text-danger validation-summary">
      <p v-for="msg in Object.values(errors).filter(Boolean)" :key="msg">{{ msg }}</p>
    </div>

    <div class="form-group">
      <label for="txtCardName">Name on card</label>
      <input id="txtCardName" type="text" class="form-control" v-model="cardName" />
      <span v-if="errors.cardName" class="text-danger">{{ errors.cardName }}</span>
    </div>
    <div class="form-group">
      <label for="txtCardNumber">Card number</label>
      <input id="txtCardNumber" type="text" class="form-control" autocomplete="off" v-model="cardNumber" />
      <span v-if="errors.cardNumber" class="text-danger">{{ errors.cardNumber }}</span>
    </div>
    <div class="form-group">
      <label for="txtExpiry">Expiry</label>
      <input id="txtExpiry" type="text" class="form-control" placeholder="MM/YY" v-model="expiry" />
      <span v-if="errors.expiry" class="text-danger">{{ errors.expiry }}</span>
    </div>
    <div class="form-group">
      <label for="txtCvv">CVV</label>
      <input id="txtCvv" type="text" class="form-control" autocomplete="off" v-model="cvv" />
      <span v-if="errors.cvv" class="text-danger">{{ errors.cvv }}</span>
    </div>
    <button class="btn btn-success" :disabled="placing" @click="placeOrder">Place Order</button>
    <router-link to="/checkout/shipping" style="margin-left:8px;">&laquo; Back to shipping</router-link>
  </div>
</template>
