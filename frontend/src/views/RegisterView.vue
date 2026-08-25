<script setup>
import { ref, reactive } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

// Mirrors Account/Register.aspx: identical fields and validator messages;
// server-side Identity errors (duplicate email, etc.) shown as text-danger.
const router = useRouter()
const auth = useAuthStore()

const email = ref('')
const fullName = ref('')
const password = ref('')
const confirmPassword = ref('')
const serverError = ref('')
const errors = reactive({ email: '', fullName: '', password: '', confirmPassword: '' })
const submitted = ref(false)

const emailRegex = /^[^@\s]+@[^@\s]+\.[^@\s]+$/

function validate() {
  errors.email = email.value.trim() === ''
    ? 'The Email field is required.'
    : (!emailRegex.test(email.value.trim()) ? 'Enter a valid email address.' : '')
  errors.fullName = fullName.value.trim() === '' ? 'The Full name field is required.' : ''
  errors.password = password.value === ''
    ? 'The Password field is required.'
    : (!/^.{6,100}$/.test(password.value) ? 'The Password must be at least 6 characters.' : '')
  errors.confirmPassword = confirmPassword.value !== password.value
    ? 'The password and confirmation do not match.'
    : ''
  return !errors.email && !errors.fullName && !errors.password && !errors.confirmPassword
}

async function submit() {
  serverError.value = ''
  submitted.value = true
  if (!validate()) return
  try {
    // The legacy app signs the user in right after registration.
    await auth.register(email.value.trim(), fullName.value.trim(), password.value)
    router.push('/products')
  } catch (e) {
    serverError.value = (e.response && e.response.data && e.response.data.error) || 'Registration failed.'
  }
}
</script>

<template>
  <div>
    <h2>Create an account</h2>
    <p v-if="serverError" class="text-danger">{{ serverError }}</p>
    <div v-if="submitted && Object.values(errors).some(Boolean)" class="text-danger validation-summary">
      <p v-for="msg in Object.values(errors).filter(Boolean)" :key="msg">{{ msg }}</p>
    </div>

    <div class="form-group">
      <label for="txtEmail">Email</label>
      <input id="txtEmail" type="email" class="form-control" v-model="email" />
      <span v-if="errors.email" class="text-danger">{{ errors.email }}</span>
    </div>
    <div class="form-group">
      <label for="txtFullName">Full name</label>
      <input id="txtFullName" type="text" class="form-control" v-model="fullName" />
      <span v-if="errors.fullName" class="text-danger">{{ errors.fullName }}</span>
    </div>
    <div class="form-group">
      <label for="txtPassword">Password</label>
      <input id="txtPassword" type="password" class="form-control" v-model="password" />
      <span v-if="errors.password" class="text-danger">{{ errors.password }}</span>
    </div>
    <div class="form-group">
      <label for="txtConfirmPassword">Confirm password</label>
      <input id="txtConfirmPassword" type="password" class="form-control" v-model="confirmPassword" />
      <span v-if="errors.confirmPassword" class="text-danger">{{ errors.confirmPassword }}</span>
    </div>
    <button class="btn btn-primary" @click="submit">Register</button>
    <router-link to="/login" style="margin-left:8px;">Already have an account? Log in</router-link>
  </div>
</template>
