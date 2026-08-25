<script setup>
import { onMounted } from 'vue'
import TheNavbar from './components/TheNavbar.vue'
import TheSidebar from './components/TheSidebar.vue'
import { useAuthStore } from './stores/auth'
import api from './services/api'

const auth = useAuthStore()

// If the browser carries a persisted login, verify the token still works
// (backend restarts invalidate server-side tokens). A silent logout on 401
// keeps the navbar honest instead of failing later at checkout.
onMounted(() => {
  const token = localStorage.getItem('auth_token')
  if (token && auth.isAuthenticated) {
    api
      .get('/Services/AuthService.svc/me', { _skip401Redirect: true })
      .then((res) => {
        if (res.data && res.data.email) auth.setUser(res.data, null)
      })
      .catch((e) => {
        if (e.response && e.response.status === 401) auth.clear()
      })
  }
})
</script>

<template>
  <div>
    <TheNavbar />
    <div class="container body-content">
      <div class="row">
        <div class="col-md-3">
          <TheSidebar />
        </div>
        <div class="col-md-9">
          <router-view />
        </div>
      </div>
      <hr />
      <footer>
        <p>&copy; {{ new Date().getFullYear() }} - Legacy eCommerce (Vue.js + WCF)</p>
      </footer>
    </div>
  </div>
</template>
