<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import api from '../services/api'
import { useCartStore } from '../stores/cart'
import { formatCurrency } from '../utils/format'

// Mirrors ProductDetail.aspx: gallery, optional variant dropdown, price,
// Add to Cart with inline "Added to cart." confirmation.
const route = useRoute()
const cart = useCartStore()

const detail = ref(null)
const notFound = ref(false)
const variantId = ref(0)
const added = ref(false)

async function load() {
  notFound.value = false
  added.value = false
  detail.value = null
  try {
    const res = await api.get(`/Services/ProductService.svc/products/${route.params.id}`)
    detail.value = res.data
    variantId.value = res.data.selectedVariantId || 0
  } catch (e) {
    if (e.response && e.response.status === 404) {
      notFound.value = true
    }
  }
}

function addToCart() {
  cart.add(detail.value.product)
  added.value = true
}

onMounted(load)
watch(() => route.params.id, load)
</script>

<template>
  <div>
    <div v-if="notFound">
      <h2>Product not found</h2>
      <p><router-link to="/products">&laquo; Back to list</router-link></p>
    </div>
    <div v-else-if="detail" class="product-detail">
      <h1>{{ detail.product.name }}</h1>
      <p>{{ detail.product.description }}</p>
      <div class="gallery">
        <a v-for="img in detail.images" :key="img.id" :href="img.url">
          <img :src="img.url" :alt="img.url" style="max-width:150px; margin:5px;" />
        </a>
      </div>
      <div class="variants" style="margin:15px 0;">
        <select v-if="detail.variants.length" class="form-control" v-model="variantId">
          <option v-for="v in detail.variants" :key="v.id" :value="v.id">{{ v.name }}</option>
        </select>
      </div>
      <p class="price"><strong>{{ formatCurrency(detail.product.price) }}</strong></p>
      <p>
        <button class="add-to-cart-btn btn btn-primary" @click="addToCart">Add to Cart</button>
        <span v-if="added" class="text-success" style="margin-left:8px;">Added to cart.</span>
      </p>
      <p style="margin-top:15px;"><router-link to="/products">&laquo; Back to list</router-link></p>
    </div>
  </div>
</template>
