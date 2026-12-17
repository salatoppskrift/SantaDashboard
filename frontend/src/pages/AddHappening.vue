<script setup lang="ts">
import { ref } from "vue";

const name = ref("");
const description = ref("");
const date = ref<number | string>("");
const number = ref<number | string>("");

const addHappening = async () => {
  const happening = {
    name: name.value,
    description: description.value,
    date: Number(date.value),
    number: Number(number.value),
  };

  const response = await fetch("/api/happenings", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(happening),
  });

  if (response.ok) {
    name.value = "";
    description.value = "";
    date.value = "";
    number.value = "";
  }
};
</script>

<template>
  <form @submit.prevent="addHappening">
    <div>
      <label
        >Name
        <input id="name" v-model="name" type="text" />
      </label>

      <label
        >Description
        <input id="description" v-model="description" type="text" />
      </label>

      <label for="date"
        >Select a date:
        <input id="date" type="date" v-model="date" />
      </label>
      <label
        >Score(10 til -10)
        <input id="number" v-model="number" type="number" />
      </label>
      <button type="submit">Legg til hendelse</button>
    </div>
  </form>
</template>
