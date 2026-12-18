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

const searchedName = ref("");

</script>

<template>
    <article>
        <details>
            <summary>
                Filtre
            </summary>
            <input type="text" name="" id="" v-model="searchedName" placeholder="Søk navn"/>
            <ul role="list filters">
                <li>
                    <input type="checkbox" name="" id=""/>
                    God
                </li>
                <li>
                    <input type="checkbox" name="" id=""/>
                    Slem
                </li>
                <li>
                    <h3>
                        Land
                    </h3>
                    <span v-for="land in children
                        .map(child => child.country)
                            .reduce<string[]>((acc, curr) =>
                                acc.includes(curr) 
                                    ? acc 
                                    : [...acc, curr], [])"
                    >
                        <input type="checkbox" >
                        {{ land }}
                    </span>
                </li>
            </ul>
        </details>
        <div>
            <ul role="list children">
                <li>
                    <div>
                        <div>Navn</div>
                        <div>Poeng</div>
                        <div></div>
                        <div>Alder</div>
                        <div>Land</div>
                    </div>
                </li>
                <li v-for="child in children" :key="child.id">
                    <RouterLink :to="{ name: 'child', params: { id: child.id } }">
                        <div>{{child.name}}</div>
                        <div>{{ child.points }}</div>
                        <div>{{ child.points === 0 
                            ? 'nøytral'
                            : child.points > 0
                                ? 'snill'
                                : 'slem'
                        }}</div>
                        <div>{{ child.age }}</div>
                        <div>{{ child.country }}</div>
                    </RouterLink>
                </li>
            </ul>
        </div>
    </article>
</template>
<style scoped>
 summary {
    font-size: 1.3rem;
    font-weight: bold;
 }
 ul {
    list-style: none;
 }
 ul:first-child {
    > li:first-child {
        font-style: italic;
        cursor: default;
        filter: saturate(0);
    }
    > li > * {
        margin: 5px;
        background-color: #a17f30;
        background: linear-gradient(90deg,rgb(156, 133, 78) 0%, rgb(219, 204, 127) 50%, rgb(255, 249, 193) 100%);
        border: 3px #7e6220 solid;
        border-radius: 20px;
        padding: 5px 20px;
        display: grid;
        grid-template-columns: 2fr repeat(3, .8fr) 5fr;
        > div:nth-child(2) {
            text-align: center;
        }
        color: black;
        text-decoration: none;
    }
    a:hover {
        filter: brightness(1.1);
    }
    a:active {
        filter: brightness(1.2);
    }
}
</style>