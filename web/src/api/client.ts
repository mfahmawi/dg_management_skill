import { devUserHeader, getDevUserId } from './devUser'

type ProblemDetails = {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number
  /** Field errors from a 400 ValidationProblem, keyed by field name. */
  readonly fieldErrors: Record<string, string[]>

  constructor(method: string, path: string, status: number, problem: ProblemDetails | null) {
    const fieldMessages = Object.values(problem?.errors ?? {}).flat()
    super(problem?.detail ?? fieldMessages[0] ?? problem?.title ?? `${method} ${path} failed with ${status}`)
    this.status = status
    this.fieldErrors = problem?.errors ?? {}
  }
}

function headers(hasBody: boolean): Record<string, string> {
  const result: Record<string, string> = { Accept: 'application/json' }
  if (hasBody) {
    result['Content-Type'] = 'application/json'
  }
  const devUserId = getDevUserId()
  if (devUserId !== null) {
    result[devUserHeader] = String(devUserId)
  }
  return result
}

async function send(method: string, path: string, body?: unknown, signal?: AbortSignal): Promise<Response> {
  const init: RequestInit = { method, signal, headers: headers(body !== undefined) }
  if (body !== undefined) {
    init.body = JSON.stringify(body)
  }
  const response = await fetch(path, init)
  if (!response.ok) {
    let problem: ProblemDetails | null = null
    try {
      problem = (await response.json()) as ProblemDetails
    } catch {
      problem = null
    }
    throw new ApiError(method, path, response.status, problem)
  }
  return response
}

export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  return (await (await send('GET', path, undefined, signal)).json()) as T
}

export async function postJson<T>(path: string, body: unknown): Promise<T> {
  return (await (await send('POST', path, body)).json()) as T
}

export async function putJson<T>(path: string, body: unknown): Promise<T> {
  return (await (await send('PUT', path, body)).json()) as T
}

export async function deleteRequest(path: string): Promise<void> {
  await send('DELETE', path)
}
