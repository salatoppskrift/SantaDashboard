<script setup lang="ts">
import TheHeader from './components/TheHeader.vue';
import TheNavigation from './components/TheNavigation.vue';

// import style from '@/style.css';
</script>

<template>
  <!-- <canvas></canvas> -->
  <div class="container">
    <div class="infinite-scrolling"></div>
    <div class="main">
      <div>
        <TheHeader/>
        <div>
          <RouterView/>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
  .container {
    overflow: hidden;
    background-color: aliceblue;
    position: relative;
    height: 100vh;
    width: 100vw;
    >* {
      position: absolute;
      top: 0;
      left: 0;
    }
  }
  
  .infinite-scrolling {
    background-color: cadetblue;
    height: 100%;
    width: 100%;
    background: url("https://elements-resized.envatousercontent.com/elements-cover-images/3d3abfe8-924c-44b0-91ef-8f74724017ba?w=866&cf_fit=scale-down&q=85&format=auto&s=4c5b2f1eed907c7602f35c18e9e5cf956c6093e17412fcc1b80933a0963ca99b");
    background-repeat: repeat;
    height: calc(577px * 3);
    animation: slide 30s linear infinite;
  }

  .main {
    width: 100%;
    height: 98%;
    display: flex;
    justify-content: center;
    > div {
      width: 70%;
      padding: 10px 30px;
      margin: 10px 0;
      border-radius: 20px;
      background: hsla(0, 0%, 100%, 0.9);
      overflow-y: scroll;
      > div {
        overflow-y: hidden;
        width: 100%;
      }
    }
  }
  
  @keyframes slide {
  0% {
    transform: translate3d(0, 0, 0);
  }
  100% {
    transform: translate3d(0, -577px, 0);
  }
}
</style>