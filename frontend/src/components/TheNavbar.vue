<script setup>
import { useAuthStore } from '../stores/auth'
import MiniCart from './MiniCart.vue'

const auth = useAuthStore()

function logOff() {
  auth.logout()
}
</script>

<template>
  <div class="navbar navbar-inverse navbar-fixed-top">
    <div class="container">
      <div class="navbar-header">
        <router-link to="/" class="navbar-brand">&#128722; Legacy Store</router-link>
      </div>
      <div class="navbar-right" style="padding:8px;">
        <div v-if="auth.isAuthenticated" class="navbar-inline">
          <span style="color:#ccc;margin-right:8px;">Hi, {{ auth.user?.email }}</span>
          <router-link to="/orders" class="btn btn-default navbar-btn">My Orders</router-link>
          <a href="#" class="btn btn-link navbar-btn" @click.prevent="logOff">Log off</a>
        </div>
        <div v-else class="navbar-inline">
          <router-link to="/login" class="btn btn-default navbar-btn">Login</router-link>
          <router-link to="/register" class="btn btn-default navbar-btn">Register</router-link>
        </div>
        <span><MiniCart /></span>
      </div>
    </div>
  </div>
</template>
