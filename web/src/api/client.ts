import { devUserHeader, getDevUserId } from './devUser'

export class ApiError extends Error {
  readonly status: number

  constructor(path: string, status: number) {
    super(`GET ${path} failed with ${status}`)
    this.status = status
  }
}

export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' }
  const devUserId = getDevUserId()
  if (devUserId !== null) {
    headers[devUserHeader] = String(devUserId)
  }

  const response = await fetch(path, { signal, headers })
  if (!response.ok) {
    throw new ApiError(path, response.status)
  }
  return (await response.json()) as T
}
