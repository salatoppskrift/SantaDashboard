<script setup lang="ts">
import { ref, onMounted } from 'vue';
import type { Child } from '@/types';

const apiUrl = import.meta.env.VITE_API_URL;

const children = ref<Child[]>([]);
const status = ref('Venter på tilkobling...');
const connected = ref(false);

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
    <h2>Dasherboard</h2>
    <main>
        <p>Vi leverer gaver til <i>{{children.length}}</i> barn rundt i verden!</p>
    </main>
</template>