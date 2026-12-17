<script setup lang="ts">
// import { children } from '@/dummyData';
import type { Child, WishItem, Happening } from '@/types';
import { ref, computed, onMounted } from 'vue';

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

// const child = ref(children[0]!);
const props = defineProps<{ id: string }>()

const child0 = computed(() => children.value.find(item => item.id === props.id));

console.log(toys.value);

</script>
<template>
    <article v-if="child0">
        <h2>{{child0.name}}</h2>
        <ul>
            <li v-for="value in [child0.age, child0.country, child0.points]">
                {{ value }}
            </li>
        </ul>
        <div>
            graf
        </div>
        <RouterLink :to="{ name: 'happening', params: { id } }">
            Legg til hendelse
        </RouterLink>
        <section>
            <h3>Ønskeliste</h3>
            <ul>
                <li v-for="wish in child0.wishlist" :key="wish.id">
                    {{ wish.name }} ({{ wish.amount }})
                </li>
            </ul>
        </section>
    </article>
    <p v-else>Finnes ikke et barn med slik en id.</p>
</template>