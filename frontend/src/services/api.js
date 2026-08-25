import axios from 'axios'

// Central axios client. In development the '/api' prefix is proxied to the
// WCF host by Vite (see vite.config.js); in production set VITE_API_BASE to
// the absolute WCF URL.
const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE || '/api'
})

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('auth_token')
  if (token) {
    config.headers.Authorization = 'Bearer ' + token
  }
  return config
})

// Global 401 handler: when the server rejects a stale/expired token (e.g.
// after a backend restart), log the user out and send them to login with a
// return URL instead of failing silently. Requests can opt out via the
// _skip401Redirect config flag (startup token validation).
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const status = error.response && error.response.status
    const skip = error.config && error.config._skip401Redirect
    if (status === 401 && !skip) {
      const { useAuthStore } = await import('../stores/auth')
      useAuthStore().clear()
      const { default: router } = await import('../router')
      const current = router.currentRoute.value
      if (current.path !== '/login') {
        router.push({ path: '/login', query: { redirect: current.fullPath } })
      }
    }
    return Promise.reject(error)
  }
)

export default api
