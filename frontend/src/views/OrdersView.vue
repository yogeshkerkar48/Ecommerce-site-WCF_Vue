<script setup>
import { ref, onMounted, nextTick } from 'vue'
import api from '../services/api'
import { formatCurrency } from '../utils/format'

// Mirrors Account/Orders.aspx: same table + jQuery DataTables enhancement.
const orders = ref([])
const loaded = ref(false)

// Legacy: ((DateTime)CreatedUtc).ToLocalTime().ToString("g")
function formatDate(iso) {
  const d = new Date(iso)
  return new Intl.DateTimeFormat('en-US', { dateStyle: 'short', timeStyle: 'short' }).format(d)
}

onMounted(async () => {
  try {
    const res = await api.get('/Services/OrderService.svc/orders')
    orders.value = res.data || []
  } catch {
    orders.value = []
  } finally {
    loaded.value = true
    await nextTick()
    if (orders.value.length && window.jQuery && window.jQuery.fn.DataTable) {
      window.jQuery('#orders-table').DataTable()
    }
  }
})
</script>

<template>
  <div>
    <h2>My Orders</h2>
    <p v-if="loaded && !orders.length">You have no orders yet. <router-link to="/products">Start shopping</router-link>.</p>
    <table v-if="orders.length" id="orders-table" class="table table-striped">
      <thead>
        <tr><th>Order #</th><th>Date</th><th>Total</th></tr>
      </thead>
      <tbody>
        <tr v-for="o in orders" :key="o.orderId">
          <td>{{ o.orderId }}</td>
          <td>{{ formatDate(o.createdUtc) }}</td>
          <td>{{ formatCurrency(o.total) }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
