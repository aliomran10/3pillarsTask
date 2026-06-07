<template>
  <EmployeesView />
</template>

<script setup>
import EmployeesView from './views/EmployeesView.vue'
</script>

<style>
*, *::before, *::after { box-sizing: border-box; }

body {
  margin: 0;
  font-family: 'Inter', 'Segoe UI', system-ui, -apple-system, sans-serif;
  background: #f3f4f6;
  color: #111827;
  -webkit-font-smoothing: antialiased;
}

#app {
  min-height: 100vh;
}
</style>
