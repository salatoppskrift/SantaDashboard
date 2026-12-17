import { computed, ref } from 'vue'

const API_BASE_URL = import.meta.env.API_URL;

export function useFetch() {
  const activeRequests = ref(0)
  const loading = computed(() => activeRequests.value > 0)
  const error = ref<string | null>(null)

  async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
    activeRequests.value++
    error.value = null

    try {
      const headers = new Headers(options.headers)

      if (options.body && !headers.has('Content-Type')) {
        headers.set('Content-Type', 'application/json')
      }

      const response = await fetch(`${API_BASE_URL}${path}`, {
        ...options,
        headers,
      })

      if (!response.ok) {
        throw new Error(`Request failed (${response.status})`)
      }

      if (response.status === 204) {
        return undefined as T
      }

      return (await response.json()) as T
    } catch (err: unknown) {
      error.value = err instanceof Error ? err.message : 'Request failed'
      throw err
    } finally {
      activeRequests.value--
    }
  }

  return { request, loading, error }
}