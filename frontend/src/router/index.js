import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useCategoryStore as useCategoriesStore } from '../stores/categories'

const routes = [
  { path: '/', name: 'home', component: () => import('../views/HomeView.vue') },
  { path: '/products', name: 'products', component: () => import('../views/ProductsView.vue') },
  { path: '/products/:id', name: 'product-detail', component: () => import('../views/ProductDetailView.vue') },
  { path: '/cart', name: 'cart', component: () => import('../views/CartView.vue') },
  { path: '/login', name: 'login', component: () => import('../views/LoginView.vue') },
  { path: '/register', name: 'register', component: () => import('../views/RegisterView.vue') },
  { path: '/orders', name: 'orders', component: () => import('../views/OrdersView.vue') },
  { path: '/checkout/address', name: 'checkout-address', component: () => import('../views/checkout/AddressView.vue') },
  { path: '/checkout/shipping', name: 'checkout-shipping', component: () => import('../views/checkout/ShippingView.vue') },
  { path: '/checkout/payment', name: 'checkout-payment', component: () => import('../views/checkout/PaymentView.vue') },
  { path: '/confirmation', name: 'confirmation', component: () => import('../views/checkout/ConfirmationView.vue') },
  { path: '/:pathMatch(.*)*', redirect: '/' }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Replaces the legacy <location deny users="?"> rule: order history and the
// whole checkout wizard require a logged-in user.
const protectedNames = ['orders', 'checkout-address', 'checkout-shipping', 'checkout-payment']

router.beforeEach((to) => {
  if (protectedNames.includes(to.name) && !useAuthStore().isAuthenticated) {
    return { path: '/login', query: { redirect: to.fullPath } }
  }
})

// Self-heal: if the sidebar's initial category fetch failed (e.g. backend
// recycling when the page was opened), retry on each navigation.
router.afterEach(() => {
  const categories = useCategoriesStore()
  if (!categories.loaded) {
    categories.ensureLoaded()
  }
})

export default router
