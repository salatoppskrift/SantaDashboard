<script setup lang="ts">
import { children } from '@/dummyData';
</script>
<template>
    <header>
        <h1>Julenissens blablabla!</h1>
    </header>
    <main>
        <p>Vi leverer gaver til <i>{{children.length}}</i> barn rundt i verden!</p>
    </main>
</template>