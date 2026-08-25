<script setup>
import { useCartStore } from '../stores/cart'

const cart = useCartStore()
</script>

<template>
  <span id="mini-cart-container">
    <router-link to="/cart" class="btn btn-default navbar-btn">
      &#128722; Cart ({{ cart.totalQuantity }}) - {{ cart.totalPriceFormatted }}
    </router-link>
  </span>
</template>
