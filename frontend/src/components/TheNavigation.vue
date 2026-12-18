<template>
    <nav role="list">
        <RouterLink to="/">Dasher - home</RouterLink>
        <RouterLink to="/apitest">TEST API</RouterLink>
        <RouterLink to="/list">Liste</RouterLink>
        <RouterLink to="/addchild">Legg til barn</RouterLink>
        <!-- <RouterLink to="Child1">barneeksempel</RouterLink> -->
    </nav>
</template>
<style scoped>
    nav {
    > a {
      padding: 0 10px;
    }
  }
</style>