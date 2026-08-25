<script setup>
import { ref, reactive } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

// Mirrors Account/Login.aspx: same fields, same validation messages,
// "Invalid login attempt." server error, ReturnUrl-style redirect guard.
const route = useRoute()
const router = useRouter()
const auth = useAuthStore()

const email = ref('')
const password = ref('')
const remember = ref(false)
const serverError = ref('')
const errors = reactive({ email: '', password: '' })
const submitted = ref(false)

function validate() {
  errors.email = email.value.trim() === '' ? 'The Email field is required.' : ''
  errors.password = password.value === '' ? 'The Password field is required.' : ''
  return !errors.email && !errors.password
}

async function submit() {
  serverError.value = ''
  submitted.value = true
  if (!validate()) return
  try {
    await auth.login(email.value.trim(), password.value)
    const redirect = route.query.redirect
    if (typeof redirect === 'string' && redirect.startsWith('/') && !redirect.startsWith('//')) {
      router.push(redirect)
    } else {
      router.push('/products')
    }
  } catch (e) {
    serverError.value = (e.response && e.response.data && e.response.data.error) || 'Invalid login attempt.'
  }
}
</script>

<template>
  <div>
    <h2>Log in</h2>
    <p v-if="serverError" class="text-danger">{{ serverError }}</p>
    <div v-if="submitted && (errors.email || errors.password)" class="text-danger validation-summary">
      <p v-for="msg in [errors.email, errors.password].filter(Boolean)" :key="msg">{{ msg }}</p>
    </div>

    <div class="form-group">
      <label for="txtEmail">Email</label>
      <input id="txtEmail" type="email" class="form-control" v-model="email" />
      <span v-if="errors.email" class="text-danger">{{ errors.email }}</span>
    </div>
    <div class="form-group">
      <label for="txtPassword">Password</label>
      <input id="txtPassword" type="password" class="form-control" v-model="password" />
      <span v-if="errors.password" class="text-danger">{{ errors.password }}</span>
    </div>
    <div class="checkbox">
      <label><input type="checkbox" v-model="remember" /> Remember me?</label>
    </div>
    <button class="btn btn-primary" @click="submit">Log in</button>
    <router-link to="/register" style="margin-left:8px;">Register</router-link>
  </div>
</template>
