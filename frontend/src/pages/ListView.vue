<script setup lang="ts">
import { children } from '@/dummyData';
import type { Child } from '@/types';

const childrensCountries = children.map(child => child.country)
    .reduce<string[]>((acc, curr) => acc.includes(curr) ? acc : [...acc, curr], []);

</script>

<template>
    <article>
        <input type="text" name="" id="">
        <ul>
            <li v-for="child in children" :key="child.id">
                {{child.name}}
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