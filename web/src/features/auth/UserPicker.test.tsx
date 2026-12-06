import type { ReactElement } from 'react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { getDevUserId } from '../../api/devUser'
import { UserPicker } from './UserPicker'

const users = [
  { id: 1, fullName: 'Omar Khalil', jobTitle: 'Engineering Manager', roles: ['Engineer', 'Manager'] },
  { id: 3, fullName: 'Karim Aziz', jobTitle: 'Junior Software Engineer', roles: ['Engineer'] },
]

function renderWithQueryClient(ui: ReactElement) {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(<QueryClientProvider client={queryClient}>{ui}</QueryClientProvider>)
}

function headerOf(call: unknown[]): string | undefined {
  const init = call[1] as RequestInit
  return (init.headers as Record<string, string>)['X-Dev-User']
}

describe('UserPicker', () => {
  let fetchMock: ReturnType<typeof vi.fn>

  beforeEach(() => {
    localStorage.clear()
    fetchMock = vi.fn((path: string, init: RequestInit) => {
      if (path === '/api/dev-auth/users') {
        return Promise.resolve(Response.json(users))
      }
      const id = (init.headers as Record<string, string>)['X-Dev-User']
      const user = users.find((u) => String(u.id) === id)
      return Promise.resolve(
        user
          ? Response.json({ employeeId: user.id, fullName: user.fullName, email: 'x@example.com', roles: user.roles })
          : new Response(null, { status: 401 }),
      )
    })
    vi.stubGlobal('fetch', fetchMock)
  })

  afterEach(() => {
    cleanup()
    vi.unstubAllGlobals()
  })

  it('lists the seeded users with their roles', async () => {
    renderWithQueryClient(<UserPicker />)

    expect(await screen.findByRole('option', { name: 'Omar Khalil (Engineer, Manager)' })).toBeInTheDocument()
    expect(screen.getByRole('option', { name: 'Karim Aziz (Engineer)' })).toBeInTheDocument()
  })

  it('sends the chosen user on API calls and shows their roles', async () => {
    renderWithQueryClient(<UserPicker />)
    await screen.findByRole('option', { name: 'Omar Khalil (Engineer, Manager)' })

    fireEvent.change(screen.getByLabelText('Signed in as'), { target: { value: '1' } })

    expect(await screen.findByText('Roles: Engineer, Manager')).toBeInTheDocument()
    expect(getDevUserId()).toBe(1)
    const meCall = fetchMock.mock.calls.find((c) => c[0] === '/api/me')
    expect(meCall && headerOf(meCall)).toBe('1')
  })

  it('sends no user header when nobody is chosen', async () => {
    renderWithQueryClient(<UserPicker />)
    await screen.findByRole('option', { name: 'Karim Aziz (Engineer)' })

    await waitFor(() => expect(fetchMock).toHaveBeenCalled())
    expect(fetchMock.mock.calls.every((c) => headerOf(c) === undefined)).toBe(true)
    expect(fetchMock.mock.calls.some((c) => c[0] === '/api/me')).toBe(false)
  })
})
