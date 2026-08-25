import { defineStore } from 'pinia'
import api from '../services/api'

// Category tree from the WCF CategoryService (cached per session in the
// legacy app via MemoryCache; here a single successful fetch per page load,
// with retries so a transient backend restart (app pool recycle) doesn't
// leave the sidebar permanently empty.
export const useCategoryStore = defineStore('categories', {
  state: () => ({
    tree: [],
    loaded: false
  }),
  actions: {
    async ensureLoaded() {
      if (this.loaded) return
      const attempts = 3
      for (let i = 0; i < attempts; i++) {
        try {
          const res = await api.get('/Services/CategoryService.svc/tree')
          this.tree = res.data || []
          this.loaded = true
          return
        } catch (e) {
          if (i < attempts - 1) {
            await new Promise((r) => setTimeout(r, 1000 * (i + 1)))
          }
        }
      }
      // Still failing: leave loaded=false so the router hook retries on
      // the next navigation once the backend is reachable again.
    }
  }
})
