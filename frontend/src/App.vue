<script setup lang="ts">
// import style from '@/style.css';
</script>

<template>
  <!-- <canvas></canvas> -->
  <header>
    <h1>
      Nordpolen Logistikk AS
    </h1>
    <nav role="list">
      <RouterLink to="/">Dasher - home</RouterLink>
      <RouterLink to="/apitest">TEST API</RouterLink>
      <RouterLink to="/list">Liste</RouterLink>
      <RouterLink to="/addchild">Legg til barn</RouterLink>
      <RouterLink to="Child1">barneeksempel</RouterLink>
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
