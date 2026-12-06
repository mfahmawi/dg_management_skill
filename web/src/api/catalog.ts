import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { deleteRequest, getJson, postJson, putJson } from './client'

export type Category = {
  id: number
  name: string
  sortOrder: number
  activeSkillCount: number
  totalSkillCount: number
}

export type Skill = {
  id: number
  categoryId: number
  categoryName: string
  name: string
  description: string | null
  isActive: boolean
}

export type CategoryInput = { name: string; sortOrder: number }
export type CreateSkillInput = { categoryId: number; name: string; description: string | null }
export type UpdateSkillInput = CreateSkillInput & { isActive: boolean }

const catalogKey = ['catalog'] as const

export function useCategories() {
  return useQuery({
    queryKey: [...catalogKey, 'categories'],
    queryFn: ({ signal }) => getJson<Category[]>('/api/categories', signal),
  })
}

/** includeInactive is Admin-only on the API. */
export function useSkills(includeInactive: boolean) {
  return useQuery({
    queryKey: [...catalogKey, 'skills', { includeInactive }],
    queryFn: ({ signal }) =>
      getJson<Skill[]>(includeInactive ? '/api/skills?includeInactive=true' : '/api/skills', signal),
    // Keep showing the current list while the other one loads, so open forms are not reset.
    placeholderData: keepPreviousData,
  })
}

function useCatalogMutation<TInput, TResult>(fn: (input: TInput) => Promise<TResult>) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: fn,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: catalogKey }),
  })
}

export const useCreateCategory = () =>
  useCatalogMutation((input: CategoryInput) => postJson<Category>('/api/categories', input))

export const useUpdateCategory = () =>
  useCatalogMutation(({ id, ...input }: CategoryInput & { id: number }) =>
    putJson<Category>(`/api/categories/${id}`, input),
  )

export const useDeleteCategory = () => useCatalogMutation((id: number) => deleteRequest(`/api/categories/${id}`))

export const useCreateSkill = () => useCatalogMutation((input: CreateSkillInput) => postJson<Skill>('/api/skills', input))

export const useUpdateSkill = () =>
  useCatalogMutation(({ id, ...input }: UpdateSkillInput & { id: number }) => putJson<Skill>(`/api/skills/${id}`, input))
