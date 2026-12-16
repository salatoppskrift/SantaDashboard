// import { ref, onMounted } from 'vue';
// import type { Child, WishItem } from '@/types';
// import {useAsyncState} from '@vueuse/core';

// const apiUrl = import.meta.env.VITE_API_URL;

// const children = ref<Child[]>([]);
// const toys = ref<WishItem[]>([]);
// const status = ref('Venter på tilkobling...');
// const connected = ref(false);
// console.log("API URL:", apiUrl);

// export async function useAPI() {
//     const testApi = async (kall: "children" | "toys") => {
//         status.value = 'Tester tilkobling...';
//         connected.value = false;
//         children.value = [];
//         toys.value = [];

//         try {
//             if (!apiUrl) {
//                 throw new Error('VITE_API_URL mangler i .env.local');
//             }

//             const response = await fetch(`${apiUrl}/${kall}}`);

//             if (!response.ok) {
//                 throw new Error(`HTTP-feil: ${response.status}`);
//             }

//             const data = await response.json();

//             if (!Array.isArray(data)) {
//                 throw new Error('Uventet svar fra API-et');
//             }

//             if (kall === "children") children.value = data;
//             else if (kall === "toys") toys.value = data;
//             connected.value = true;
//             status.value = `Tilkoblet! ${response.status} OK`;

//         } catch (error) {
//             status.value = `Feil: ${error}`;
//             console.error(error);
//         }
//     };

//     onMounted(() => testApi("children"));
//     onMounted(() => testApi("toys"));

//     await { children, toys, useAPI, status, connected, apiUrl };
// }