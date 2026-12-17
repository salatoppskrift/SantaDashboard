// import type { MaybeRefOrGetter, ref } from 'vue';
// import { shallowRef } from 'vue';

// export function useFetch<T>(url: MaybeRefOrGetter<string>) {
//   const data = shallowRef<T | null>(null)
//   const isLoading = shallowRef(true)
//   const error = shallowRef<Error | null>(null)

//   const execute = async () => {
//     isLoading.value = true
//     try {
//       const response = await fetch(toValue(url))
//       data.value = await response.json()
//     } catch (e) {
//       error.value = e as Error
//     } finally {
//       isLoading.value = false
//     }
//   }

//   execute()

//   const shell = { data, isLoading, error, execute }

//   return {
//     ...shell,
//     // Make it awaitable
//     then<TResult>(
//       onFulfilled?: (value: typeof shell) => TResult
//     ): Promise<TResult> {
//       return new Promise((resolve) => {
//         watch(isLoading, (loading) => {
//           if (!loading) resolve(onFulfilled?.(shell) as TResult)
//         }, { immediate: true })
//       })
//     }
//   }
// }