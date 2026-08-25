<script setup>
defineProps({
  node: { type: Object, required: true }
})
</script>

<template>
  <ul v-if="node.children && node.children.length">
    <li v-for="child in node.children" :key="child.id">
      <router-link :to="'/products?categoryId=' + child.id">{{ child.name }}</router-link>
      <CategoryNode v-if="child.children && child.children.length" :node="child" />
    </li>
  </ul>
</template>
