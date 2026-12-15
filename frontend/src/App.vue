<script setup lang="ts"></script>

<template>
  <nav>
    <RouterLink to="/">Dasher</RouterLink>
    <RouterLink to="/list">Liste</RouterLink>
    <RouterLink to="/addchild">Legg til barn</RouterLink>
  </nav>
  <RouterView/>
</template>

<style scoped>
  nav {
    > a {
      padding: 0 10px;
    }
  }
</style>
