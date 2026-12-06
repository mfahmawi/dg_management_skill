import { useQuery } from '@tanstack/react-query'
import { getJson } from './client'

export type Role = 'Engineer' | 'Manager' | 'Admin'

export type DevUser = {
  id: number
  fullName: string
  jobTitle: string
  roles: Role[]
}

export type Me = {
  employeeId: number
  fullName: string
  email: string
  roles: Role[]
}

export function useDevUsers() {
  return useQuery({
    queryKey: ['dev-auth', 'users'],
    queryFn: ({ signal }) => getJson<DevUser[]>('/api/dev-auth/users', signal),
  })
}

/** The signed-in user. Pass the chosen dev user id so each user has its own cache entry. */
export function useMe(devUserId: number | null) {
  return useQuery({
    queryKey: ['me', devUserId],
    queryFn: ({ signal }) => getJson<Me>('/api/me', signal),
    enabled: devUserId !== null,
    retry: false,
  })
}
