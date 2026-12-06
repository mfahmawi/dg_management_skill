import type { ReactElement } from 'react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { cleanup, fireEvent, render, screen, waitFor, within } from '@testing-library/react'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { setDevUserId } from '../../api/devUser'
import { CatalogPage } from './CatalogPage'

const admin = { employeeId: 6, fullName: 'Maya Hamdan', email: 'maya@example.com', roles: ['Engineer', 'Admin'] }
const engineer = { employeeId: 5, fullName: 'Karim Aziz', email: 'karim@example.com', roles: ['Engineer'] }
const categories = [
  { id: 1, name: 'Backend (.NET)', sortOrder: 1, activeSkillCount: 1, totalSkillCount: 1 },
  { id: 9, name: 'Empty', sortOrder: 2, activeSkillCount: 0, totalSkillCount: 0 },
]
const skills = [
  { id: 1, categoryId: 1, categoryName: 'Backend (.NET)', name: 'C#', description: 'Language', isActive: true },
]

type Call = { url: string; method: string; body: unknown }

function renderPage(ui: ReactElement) {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(<QueryClientProvider client={queryClient}>{ui}</QueryClientProvider>)
}

describe('CatalogPage', () => {
  let calls: Call[]
  let me: typeof admin

  beforeEach(() => {
    calls = []
    me = admin
    setDevUserId(6)
    vi.stubGlobal(
      'fetch',
      vi.fn((url: string, init: RequestInit) => {
        const method = init.method ?? 'GET'
        calls.push({ url, method, body: init.body ? JSON.parse(init.body as string) : undefined })
        if (url === '/api/me') return Promise.resolve(Response.json(me))
        if (url === '/api/categories' && method === 'GET') return Promise.resolve(Response.json(categories))
        if (url.startsWith('/api/skills') && method === 'GET') return Promise.resolve(Response.json(skills))
        if (url === '/api/skills' && method === 'POST') {
          return Promise.resolve(
            Response.json(
              { title: 'Duplicate skill', detail: "'Backend (.NET)' already has a skill named 'C#'." },
              { status: 409 },
            ),
          )
        }
        if (url === '/api/skills/1' && method === 'PUT') return Promise.resolve(Response.json(skills[0]))
        return Promise.resolve(new Response(null, { status: 404 }))
      }),
    )
  })

  afterEach(() => {
    cleanup()
    vi.unstubAllGlobals()
    localStorage.clear()
  })

  it('tells non-admins the page is for admins only', async () => {
    me = engineer

    renderPage(<CatalogPage />)

    expect(await screen.findByText(/Admins only/)).toBeInTheDocument()
    expect(calls.some((c) => c.url === '/api/categories')).toBe(false)
  })

  it('shows categories with their skills, and delete only for empty categories', async () => {
    renderPage(<CatalogPage />)

    const backend = await screen.findByRole('region', { name: 'Backend (.NET)' })
    expect(within(backend).getByText('C#')).toBeInTheDocument()
    expect(within(backend).queryByRole('button', { name: 'Delete' })).not.toBeInTheDocument()
    const empty = screen.getByRole('region', { name: 'Empty' })
    expect(within(empty).getByRole('button', { name: 'Delete' })).toBeInTheDocument()
  })

  it('adds a skill and shows the API error when it is a duplicate', async () => {
    renderPage(<CatalogPage />)
    await screen.findByRole('region', { name: 'Backend (.NET)' })

    fireEvent.change(screen.getByLabelText('New skill in Backend (.NET)'), { target: { value: 'C#' } })
    fireEvent.click(within(screen.getByRole('region', { name: 'Backend (.NET)' })).getByRole('button', { name: 'Add skill' }))

    expect(await screen.findByRole('alert')).toHaveTextContent("already has a skill named 'C#'")
    expect(calls.find((c) => c.method === 'POST')?.body).toEqual({ categoryId: 1, name: 'C#', description: null })
  })

  it('hides a skill by setting isActive to false', async () => {
    renderPage(<CatalogPage />)

    fireEvent.click(await screen.findByRole('button', { name: 'Hide C#' }))

    await waitFor(() => expect(calls.some((c) => c.method === 'PUT')).toBe(true))
    expect(calls.find((c) => c.method === 'PUT')?.body).toEqual({
      categoryId: 1,
      name: 'C#',
      description: 'Language',
      isActive: false,
    })
  })
})
