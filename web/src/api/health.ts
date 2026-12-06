import { useQuery } from '@tanstack/react-query'
import { getJson } from './client'

export type HealthResponse = {
  status: string
}

export function getHealth(signal?: AbortSignal): Promise<HealthResponse> {
  return getJson<HealthResponse>('/api/health', signal)
}

export function useHealth() {
  return useQuery({
    queryKey: ['health'],
    queryFn: ({ signal }) => getHealth(signal),
  })
}
