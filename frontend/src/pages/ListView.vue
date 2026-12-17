<script setup lang="ts">
import { ref, onMounted } from 'vue';
import type { Child, Happening, WishItem } from '@/types';

const apiUrl = import.meta.env.VITE_API_URL;

const children = ref<Child[]>([]);
const happenings = ref<Happening[]>([]);
const toys = ref<WishItem[]>([]);
const status = ref('Venter på tilkobling...');
const connected = ref(false);

const testApi = async (kall: '/children' | '/toys' | '/happenings') => {
    status.value = 'Tester tilkobling...';
    connected.value = false;
    if (kall === '/children') children.value = [];
    else if (kall === '/happenings') happenings.value = [];
    else if (kall === '/toys') toys.value = [];
    else return;

    try {
        if (!apiUrl) {
            throw new Error('VITE_API_URL mangler i .env.local');
        }

        const response = await fetch(`${apiUrl}${kall}`);

        if (!response.ok) {
            throw new Error(`HTTP-feil: ${response.status}`);
        }

        const data = await response.json();

        if (!Array.isArray(data)) {
            throw new Error('Uventet svar fra API-et');
        }

        if (kall === '/children') children.value = data;
        else if (kall === '/happenings') happenings.value = data;
        else if (kall === '/toys') toys.value = data;
        connected.value = true;
        status.value = `Tilkoblet! ${response.status} OK`;

    } catch (error) {
        status.value = `Feil: ${error}`;
        console.error(error);
    }
};

onMounted(() => testApi('/children'));
onMounted(() => testApi('/toys'));
onMounted(() => testApi('/happenings'));

const childrensCountries = children.value.map(child => child.country)
    .reduce<string[]>((acc, curr) => acc.includes(curr) ? acc : [...acc, curr], []);

</script>

<template>
    <article>
        <input type="text" name="" id="">
        <ul>
            <li v-for="child in children" :key="child.id">
                <RouterLink :to="{ name: 'child', params: { id: child.id } }">
                    {{child.name}}
                </RouterLink>
            </li>
        </ul>
        <div>
            Filtre
            <ul>
                <li>Gode</li>
                <li>Slemme</li>
                <li>
                    <p>
                        Land
                    </p>
                    <span v-for="land in childrensCountries">
                        <input type="checkbox" >
                        {{ land }}
                    </span>
                </li>
            </ul>
        </div>
    </article>
</template>