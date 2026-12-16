<script setup lang="ts">
import { ref } from 'vue';

const name = ref("");
const age = ref<number | string>("");
const country = ref("");

// const apiUrl = import.meta.env.API_URL;
// console.log(apiUrl);
const addChild = async () => {
  const child = {
    name: name.value,
    age: Number(age.value),
    country: country.value,
  };
      /* Bytt ut fetchen med faktiske api endepunkt når det kommer */
  const response = await fetch (`https://localhost:5146/api/children`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(child),
  });

  if (response.ok) {
    name.value = "";
    age.value = "";
    country.value = "";
  }
};
</script>

<template>
    <form @submit.prevent="addChild">
      <div>
      <h1> Add a new child </h1>
      </div>

      <div>
        <label for="name">Name</label>
        <input id="name" v-model="name" type="text" required />

        <label for="age">Age</label>
        <input id="age" v-model="age" type="text" required />

        <label for="country">Country</label>
        <input id="country" v-model="country" type="text" required />

        <button type="submit"> Add Child </button>
      </div>
    </form>
</template>
