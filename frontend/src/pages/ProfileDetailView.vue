<script setup lang="ts">
import { children } from '@/dummyData';
import { ref } from 'vue';
const child = ref(children[0]!);
</script>
<template>
    <article>
        <h2>{{child?.name}}</h2>
        <ul>
            <li>
                alder, land, etc
            </li>
        </ul>
        <div>
            graf
        </div>
        <section>
            <h2>Ønskeliste</h2>
            <ul>
                <li>Item 0</li>
            </ul>
        </section>
    </article>
</template>