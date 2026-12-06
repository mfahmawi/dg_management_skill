import { useState } from 'react'
import { hasRole, useMe } from '../../api/auth'
import { useCategories, useCreateCategory, useSkills } from '../../api/catalog'
import { CategoryCard } from './CategoryCard'
import { ErrorText, inputClass, primaryButton } from './ui'

/** SPEC.md screen 1: Admins manage categories and skills. */
export function CatalogPage() {
  const me = useMe()

  if (me.isPending) {
    return <p className="text-gray-500">Loading…</p>
  }
  if (!hasRole(me.data, 'Admin')) {
    return (
      <div>
        <h1 className="mb-2 text-2xl font-semibold">Skill catalog</h1>
        <p className="text-gray-600">Admins only. Pick an Admin in “Signed in as”.</p>
      </div>
    )
  }
  return <AdminCatalog />
}

function AdminCatalog() {
  const [showHidden, setShowHidden] = useState(false)
  const categories = useCategories()
  const skills = useSkills(showHidden)

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold">Skill catalog</h1>
          <p className="text-sm text-gray-600">
            Hidden skills cannot be rated but keep their ratings and history.
          </p>
        </div>
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={showHidden} onChange={(e) => setShowHidden(e.target.checked)} />
          Show hidden skills
        </label>
      </div>

      <AddCategoryForm nextSortOrder={(categories.data?.length ?? 0) + 1} />

      {(categories.isPending || skills.isPending) && <p className="text-gray-500">Loading…</p>}
      {(categories.isError || skills.isError) && <ErrorText error={categories.error ?? skills.error} />}

      {categories.data && skills.data && (
        <div className="space-y-4">
          {categories.data.map((category) => (
            <CategoryCard
              key={category.id}
              category={category}
              categories={categories.data}
              skills={skills.data.filter((s) => s.categoryId === category.id)}
            />
          ))}
        </div>
      )}
    </div>
  )
}

function AddCategoryForm({ nextSortOrder }: { nextSortOrder: number }) {
  const [name, setName] = useState('')
  const create = useCreateCategory()

  return (
    <form
      className="flex flex-wrap items-start gap-2 rounded border border-dashed border-gray-300 p-3"
      onSubmit={(e) => {
        e.preventDefault()
        create.mutate({ name, sortOrder: nextSortOrder }, { onSuccess: () => setName('') })
      }}
    >
      <input
        aria-label="New category name"
        placeholder="New category name"
        className={inputClass}
        value={name}
        onChange={(e) => setName(e.target.value)}
      />
      <button type="submit" className={primaryButton} disabled={create.isPending || name.trim() === ''}>
        Add category
      </button>
      {create.isError && <ErrorText error={create.error} />}
    </form>
  )
}
