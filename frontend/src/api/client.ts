// One place that talks to the API: adds the token, turns errors into ApiError,
// and handles 204 No Content. Every page calls apiFetch instead of fetch.

const TOKEN_KEY = 'attendance.session'

export class ApiError extends Error {
  status: number
  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

export function readToken(): string | null {
  const saved = sessionStorage.getItem(TOKEN_KEY)
  return saved ? (JSON.parse(saved) as { token: string }).token : null
}

export async function apiFetch<T>(path: string, options: { method?: string; body?: unknown } = {}): Promise<T> {
  const headers: Record<string, string> = {}
  const token = readToken()
  if (token) headers['Authorization'] = `Bearer ${token}`
  if (options.body !== undefined) headers['Content-Type'] = 'application/json'

  const response = await fetch(`/api${path}`, {
    method: options.method ?? 'GET',
    headers,
    body: options.body === undefined ? undefined : JSON.stringify(options.body),
  })

  if (!response.ok) {
    throw new ApiError(response.status, (await response.text()) || response.statusText)
  }
  if (response.status === 204) return undefined as T
  return (await response.json()) as T
}

export { TOKEN_KEY }
