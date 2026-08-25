<script setup>
import CategoryNode from './CategoryNode.vue'
import { useCategoryStore } from '../stores/categories'

const categories = useCategoryStore()
categories.ensureLoaded()
</script>

<template>
  <div>
    <h4>Categories</h4>
    <ul class="nav nav-pills nav-stacked">
      <li><router-link to="/products">All</router-link></li>
      <li v-for="node in categories.tree" :key="node.id">
        <router-link :to="'/products?categoryId=' + node.id">{{ node.name }}</router-link>
        <CategoryNode :node="node" />
      </li>
    </ul>
  </div>
</template>
