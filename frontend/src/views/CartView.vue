<script setup>
import { reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useCartStore } from '../stores/cart'
import { useAuthStore } from '../stores/auth'
import { formatCurrency } from '../utils/format'

// Mirrors Cart.aspx + CartTable.ascx: per-row quantity inputs with explicit
// Update/Remove (the legacy ItemCommand buttons), totals row, and the
// checkout link that only appears when the cart has items.
const router = useRouter()
const cart = useCartStore()
const auth = useAuthStore()

// Checkout requires a logged-in user; send anonymous visitors to login and
// bring them back to the checkout wizard afterwards.
function proceedToCheckout() {
  if (!auth.isAuthenticated) {
    router.push({ path: '/login', query: { redirect: '/checkout/address' } })
  } else {
    router.push('/checkout/address')
  }
}

// Local editable copies so typing a quantity does not change the cart
// until Update is pressed (same behavior as the legacy postback form).
const qty = reactive({})
cart.lines.forEach((l) => (qty[l.productId] = l.quantity))
cart.$subscribe(() => {
  cart.lines.forEach((l) => {
    if (!(l.productId in qty)) qty[l.productId] = l.quantity
  })
})

function updateLine(productId) {
  const value = parseInt(qty[productId], 10)
  if (!isNaN(value)) cart.updateQuantity(productId, value)
}

function removeLine(productId) {
  cart.remove(productId)
  delete qty[productId]
}
</script>

<template>
  <div>
    <h2>Your Cart</h2>
    <div id="cart-table">
      <p v-if="!cart.lines.length">Your cart is empty.</p>
      <table v-else class="table">
        <thead>
          <tr><th>Product</th><th>Price</th><th>Qty</th><th>Line total</th><th></th></tr>
        </thead>
        <tbody>
          <tr v-for="line in cart.lines" :key="line.productId" :data-product-id="line.productId">
            <td>{{ line.name }}</td>
            <td>{{ formatCurrency(line.price) }}</td>
            <td>
              <input type="number" min="0" class="form-control cart-qty" style="width:80px"
                     v-model="qty[line.productId]" />
            </td>
            <td>{{ formatCurrency(line.price * line.quantity) }}</td>
            <td>
              <a href="#" class="btn btn-default btn-sm" @click.prevent="updateLine(line.productId)">Update</a>
              <a href="#" class="btn btn-danger btn-sm cart-remove" @click.prevent="removeLine(line.productId)">Remove</a>
            </td>
          </tr>
        </tbody>
        <tfoot>
          <tr>
            <th colspan="3" class="text-right">Total</th>
            <th>{{ cart.totalPriceFormatted }}</th>
            <th></th>
          </tr>
        </tfoot>
      </table>
    </div>
    <p>
      <a v-if="cart.lines.length" href="#" class="btn btn-success" @click.prevent="proceedToCheckout">Proceed to Checkout</a>
      <router-link to="/products" style="margin-left:8px;">&laquo; Continue shopping</router-link>
    </p>
  </div>
</template>
