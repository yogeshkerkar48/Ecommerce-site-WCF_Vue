import { createApp } from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'

// Bootstrap 3.4.1 + Site.css copied verbatim from the legacy Web Forms
// project so the UI stays pixel-identical.
import './assets/css/bootstrap.css'
import './assets/css/Site.css'

const app = createApp(App)
app.use(createPinia())
app.use(router)
app.mount('#app')
