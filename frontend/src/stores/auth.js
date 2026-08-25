import { defineStore } from 'pinia'
import api from '../services/api'

// Auth state backed by the WCF AuthService (ASP.NET Identity). Token and
// user are persisted in localStorage (replaces the OWIN cookie).
export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: JSON.parse(localStorage.getItem('auth_user') || 'null')
  }),
  getters: {
    isAuthenticated: (state) => !!state.user
  },
  actions: {
    setUser(user, token) {
      this.user = user
      localStorage.setItem('auth_user', JSON.stringify(user))
      if (token) localStorage.setItem('auth_token', token)
    },
    async login(email, password) {
      const res = await api.post('/Services/AuthService.svc/login', { email, password, rememberMe: false })
      this.setUser(res.data.user, res.data.token)
      return res.data.user
    },
    async register(email, fullName, password) {
      const res = await api.post('/Services/AuthService.svc/register', { email, fullName, password })
      this.setUser(res.data.user, res.data.token)
      return res.data.user
    },
    async logout() {
      try {
        await api.post('/Services/AuthService.svc/logout', {})
      } catch {
        // Token already invalid/expired - nothing to do.
      }
      this.clear()
    },
    clear() {
      this.user = null
      localStorage.removeItem('auth_user')
      localStorage.removeItem('auth_token')
    }
  }
})
