<script setup>
import { ref, watch, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import api from '../services/api'
import { useCartStore } from '../stores/cart'
import { formatCurrency } from '../utils/format'

// Mirrors Products.aspx + ProductList.ascx: filter form (postback state in
// the legacy app) + product grid; categoryId comes from the URL (sidebar).
const route = useRoute()
const cart = useCartStore()

const products = ref([])
const loading = ref(false)
const minPrice = ref('')
const maxPrice = ref('')
const sortBy = ref('name')

async function load() {
  loading.value = true
  try {
    const params = {}
    if (route.query.categoryId) params.categoryId = route.query.categoryId
    if (minPrice.value !== '') params.minPrice = minPrice.value
    if (maxPrice.value !== '') params.maxPrice = maxPrice.value
    if (sortBy.value) params.sortBy = sortBy.value
    const res = await api.get('/Services/ProductService.svc/products', { params })
    products.value = res.data.products || []
  } catch {
    products.value = []
  } finally {
    loading.value = false
  }
}

// Sidebar navigation = fresh page load in the legacy app: reset filters.
watch(
  () => route.query.categoryId,
  () => {
    minPrice.value = ''
    maxPrice.value = ''
    sortBy.value = 'name'
    load()
  }
)

onMounted(load)
</script>

<template>
  <div>
    <h2>Products</h2>
    <div class="form-inline" style="margin-bottom:15px;">
      <input type="number" step="0.01" class="form-control" placeholder="Min price" v-model="minPrice" />
      <input type="number" step="0.01" class="form-control" placeholder="Max price" v-model="maxPrice" />
      <select class="form-control" v-model="sortBy">
        <option value="name">Name</option>
        <option value="price_asc">Price: Low to High</option>
        <option value="price_desc">Price: High to Low</option>
      </select>
      <button class="btn btn-default" @click="load">Apply</button>
    </div>
    <div id="product-grid">
      <div class="row">
        <div class="col-md-4" v-for="p in products" :key="p.id">
          <div class="product-card" :data-product-id="p.id">
            <router-link :to="'/products/' + p.id">
              <img :src="p.thumbnailUrl" :alt="p.name" />
              <h4>{{ p.name }}</h4>
            </router-link>
            <span class="price">{{ formatCurrency(p.price) }}</span>
            <a href="#" class="add-to-cart-btn btn btn-primary" @click.prevent="cart.add(p)">Add to Cart</a>
          </div>
        </div>
      </div>
      <p v-if="!loading && !products.length">No products match your filter.</p>
    </div>
  </div>
</template>
