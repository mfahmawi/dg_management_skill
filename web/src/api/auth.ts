import { useQuery } from '@tanstack/react-query'
import { getJson } from './client'
import { getDevUserId } from './devUser'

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

/** The signed-in user, or null when nobody is chosen. Switching user resets this query. */
export function useMe() {
  return useQuery({
    queryKey: ['me'],
    queryFn: ({ signal }) => (getDevUserId() === null ? null : getJson<Me>('/api/me', signal)),
    retry: false,
  })
}

export function hasRole(me: Me | null | undefined, role: Role): boolean {
  return me?.roles.includes(role) ?? false
}
