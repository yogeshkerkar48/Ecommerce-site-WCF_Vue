import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

// Dev proxy: frontend calls /api/... which is forwarded to the WCF host,
// so no CORS is needed during development.
export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5175,
    strictPort: true,
    proxy: {
      '/api': {
        target: 'http://localhost:52001',
        changeOrigin: true,
        rewrite: (path) => path.replace(/^\/api/, '')
      }
    }
  }
})
