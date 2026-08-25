<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useCartStore } from '../../stores/cart'
import { useCheckoutStore } from '../../stores/checkout'
import { useAuthStore } from '../../stores/auth'

// Mirrors Checkout/Address.aspx: identical fields and validator messages,
// prefilled from the logged-in user (or saved wizard state).
const router = useRouter()
const cart = useCartStore()
const checkout = useCheckoutStore()
const auth = useAuthStore()

const fullName = ref('')
const email = ref('')
const addressLine = ref('')
const city = ref('')
const postalCode = ref('')
const country = ref('')
const errors = reactive({})
const submitted = ref(false)

onMounted(() => {
  // Same guards as the legacy wizard.
  if (!cart.lines.length) {
    router.replace('/cart')
    return
  }
  const saved = checkout.address
  fullName.value = saved?.fullName || auth.user?.fullName || ''
  email.value = saved?.email || auth.user?.email || ''
  addressLine.value = saved?.addressLine || ''
  city.value = saved?.city || ''
  postalCode.value = saved?.postalCode || ''
  country.value = saved?.country || ''
})

const emailRegex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/

function validate() {
  errors.fullName = fullName.value.trim() === '' ? 'The Full name field is required.' : ''
  errors.email = email.value.trim() === ''
    ? 'The Email field is required.'
    : (!emailRegex.test(email.value.trim()) ? 'Enter a valid email address.' : '')
  errors.addressLine = addressLine.value.trim() === '' ? 'The Address field is required.' : ''
  errors.city = city.value.trim() === '' ? 'The City field is required.' : ''
  errors.postalCode = postalCode.value.trim() === '' ? 'The Postal code field is required.' : ''
  errors.country = country.value.trim() === '' ? 'The Country field is required.' : ''
  return Object.values(errors).every((e) => !e)
}

function submit() {
  submitted.value = true
  if (!validate()) return
  checkout.setAddress({
    fullName: fullName.value.trim(),
    email: email.value.trim(),
    addressLine: addressLine.value.trim(),
    city: city.value.trim(),
    postalCode: postalCode.value.trim(),
    country: country.value.trim()
  })
  router.push('/checkout/shipping')
}
</script>

<template>
  <div>
    <h2>Checkout &mdash; Step 1 of 3: Address</h2>
    <div v-if="submitted && Object.values(errors).some(Boolean)" class="text-danger validation-summary">
      <p v-for="msg in Object.values(errors).filter(Boolean)" :key="msg">{{ msg }}</p>
    </div>

    <div class="form-group">
      <label for="txtFullName">Full name</label>
      <input id="txtFullName" type="text" class="form-control" v-model="fullName" />
      <span v-if="errors.fullName" class="text-danger">{{ errors.fullName }}</span>
    </div>
    <div class="form-group">
      <label for="txtEmail">Email</label>
      <input id="txtEmail" type="email" class="form-control" v-model="email" />
      <span v-if="errors.email" class="text-danger">{{ errors.email }}</span>
    </div>
    <div class="form-group">
      <label for="txtAddressLine">Address</label>
      <input id="txtAddressLine" type="text" class="form-control" v-model="addressLine" />
      <span v-if="errors.addressLine" class="text-danger">{{ errors.addressLine }}</span>
    </div>
    <div class="form-group">
      <label for="txtCity">City</label>
      <input id="txtCity" type="text" class="form-control" v-model="city" />
      <span v-if="errors.city" class="text-danger">{{ errors.city }}</span>
    </div>
    <div class="form-group">
      <label for="txtPostalCode">Postal code</label>
      <input id="txtPostalCode" type="text" class="form-control" v-model="postalCode" />
      <span v-if="errors.postalCode" class="text-danger">{{ errors.postalCode }}</span>
    </div>
    <div class="form-group">
      <label for="txtCountry">Country</label>
      <input id="txtCountry" type="text" class="form-control" v-model="country" />
      <span v-if="errors.country" class="text-danger">{{ errors.country }}</span>
    </div>
    <button class="btn btn-primary" @click="submit">Continue to Shipping</button>
    <router-link to="/cart" style="margin-left:8px;">&laquo; Back to cart</router-link>
  </div>
</template>
