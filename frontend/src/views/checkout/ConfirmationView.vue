<script setup>
import { useRoute } from 'vue-router'
import { formatCurrency } from '../../utils/format'

// Mirrors Checkout/Confirmation.aspx: order number + total (legacy carried
// the total via a one-shot session value; here via the redirect query).
const route = useRoute()
const orderId = route.query.orderId || ''
const total = parseFloat(route.query.total || '0')
</script>

<template>
  <div class="jumbotron">
    <h1>&#9989; Thank you!</h1>
    <p class="lead">Your order <strong>#{{ orderId }}</strong> has been placed.</p>
    <p>Total charged: <strong>{{ formatCurrency(total) }}</strong></p>
    <router-link to="/products" class="btn btn-primary">Continue shopping</router-link>
  </div>
</template>
