<script setup lang="ts">
// import style from '@/style.css';
</script>

<template>
  <!-- <canvas></canvas> -->
  <header>
    <nav>
      <RouterLink to="/">Dasher</RouterLink>
      <RouterLink to="/list">Liste</RouterLink>
      <RouterLink to="/addchild">Legg til barn</RouterLink>
    </nav>
  </header>
  <RouterView/>
</template>

<style scoped>
  nav {
    > a {
      padding: 0 10px;
    }
  }
  canvas {
    height: 100%;
    left: 0;
    position: absolute;
    top: 0;
    width: 100%;
  }
</style>
