<script setup lang="ts">
import { ref, onMounted } from 'vue';
import type { Child } from '@/types';

const apiUrl = import.meta.env.VITE_API_URL;

const children = ref<Child[]>([]);
const status = ref('Venter på tilkobling...');
const connected = ref(false);
console.log("API URL:", apiUrl);

const testApi = async () => {
    status.value = 'Tester tilkobling...';
    connected.value = false;
    children.value = [];

    try {
        if (!apiUrl) {
            throw new Error('VITE_API_URL mangler i .env.local');
        }

        const response = await fetch(`${apiUrl}/children`);

        if (!response.ok) {
            throw new Error(`HTTP-feil: ${response.status}`);
        }

        const data = await response.json();

        if (!Array.isArray(data)) {
            throw new Error('Uventet svar fra API-et');
        }

        children.value = data;
        connected.value = true;
        status.value = `Tilkoblet! ${response.status} OK`;

    } catch (error) {
        status.value = `Feil: ${error}`;
        console.error(error);
    }
};

onMounted(testApi);
</script>

<template>
    <main>
        <h1>Santa Dashboard - API Test</h1>

        <p>API URL: {{ apiUrl }}</p>

        <h2 :style="{ color: connected ? 'green' : 'red' }">
            {{ status }}
        </h2>

        <button @click="testApi">
            Test tilkobling
        </button>

        <section v-if="connected">
            <h2>Antall barn: {{ children.length }}</h2>

            <p v-if="children.length === 0">
                Databasen inneholder ingen barn.
            </p>

            <ul>
                <li v-for="child in children" :key="child.id">
                    {{ child.name }} -
                    {{ child.country }} -
                    {{ child.points }} poeng
                </li>
            </ul>

            <h3>Rådata fra backend</h3>
            <pre>{{ JSON.stringify(children, null, 2) }}</pre>
        </section>
    </main>
</template>
