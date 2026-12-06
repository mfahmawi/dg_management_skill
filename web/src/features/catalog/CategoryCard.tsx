import { useState } from 'react'
import type { Category, Skill } from '../../api/catalog'
import { useCreateSkill, useDeleteCategory, useUpdateCategory } from '../../api/catalog'
import { SkillRow } from './SkillRow'
import { dangerButton, ErrorText, inputClass, primaryButton, secondaryButton } from './ui'

type Props = {
  category: Category
  categories: Category[]
  skills: Skill[]
}

export function CategoryCard({ category, categories, skills }: Props) {
  const [editing, setEditing] = useState(false)
  const [confirmDelete, setConfirmDelete] = useState(false)
  const remove = useDeleteCategory()

  return (
    <section className="rounded border border-gray-200 bg-white" aria-label={category.name}>
      <div className="flex flex-wrap items-center justify-between gap-2 border-b border-gray-100 p-3">
        {editing ? (
          <EditCategoryForm category={category} onDone={() => setEditing(false)} />
        ) : (
          <>
            <h2 className="font-semibold">
              {category.name}{' '}
              <span className="text-sm font-normal text-gray-500">
                · {category.activeSkillCount} active
                {category.totalSkillCount > category.activeSkillCount &&
                  `, ${category.totalSkillCount - category.activeSkillCount} hidden`}
              </span>
            </h2>
            <div className="flex gap-2">
              <button type="button" className={secondaryButton} onClick={() => setEditing(true)}>
                Edit
              </button>
              {category.totalSkillCount === 0 &&
                (confirmDelete ? (
                  <button type="button" className={dangerButton} onClick={() => remove.mutate(category.id)}>
                    Confirm delete
                  </button>
                ) : (
                  <button type="button" className={dangerButton} onClick={() => setConfirmDelete(true)}>
                    Delete
                  </button>
                ))}
            </div>
          </>
        )}
        {remove.isError && <ErrorText error={remove.error} />}
      </div>

      <table className="w-full text-left text-sm">
        <tbody>
          {skills.map((skill) => (
            <SkillRow key={skill.id} skill={skill} categories={categories} />
          ))}
          {skills.length === 0 && (
            <tr>
              <td className="p-3 text-gray-500">No skills yet.</td>
            </tr>
          )}
        </tbody>
      </table>

      <AddSkillForm categoryId={category.id} categoryName={category.name} />
    </section>
  )
}

function EditCategoryForm({ category, onDone }: { category: Category; onDone: () => void }) {
  const [name, setName] = useState(category.name)
  const [sortOrder, setSortOrder] = useState(category.sortOrder)
  const update = useUpdateCategory()

  return (
    <form
      className="flex flex-wrap items-center gap-2"
      onSubmit={(e) => {
        e.preventDefault()
        update.mutate({ id: category.id, name, sortOrder }, { onSuccess: onDone })
      }}
    >
      <input aria-label="Category name" className={inputClass} value={name} onChange={(e) => setName(e.target.value)} />
      <input
        aria-label="Sort order"
        type="number"
        className={`${inputClass} w-20`}
        value={sortOrder}
        onChange={(e) => setSortOrder(Number(e.target.value))}
      />
      <button type="submit" className={primaryButton} disabled={update.isPending}>
        Save
      </button>
      <button type="button" className={secondaryButton} onClick={onDone}>
        Cancel
      </button>
      {update.isError && <ErrorText error={update.error} />}
    </form>
  )
}

function AddSkillForm({ categoryId, categoryName }: { categoryId: number; categoryName: string }) {
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const create = useCreateSkill()

  return (
    <form
      className="flex flex-wrap items-start gap-2 border-t border-gray-100 p-3"
      onSubmit={(e) => {
        e.preventDefault()
        create.mutate(
          { categoryId, name, description: description || null },
          {
            onSuccess: () => {
              setName('')
              setDescription('')
            },
          },
        )
      }}
    >
      <input
        aria-label={`New skill in ${categoryName}`}
        placeholder="New skill"
        className={inputClass}
        value={name}
        onChange={(e) => setName(e.target.value)}
      />
      <input
        aria-label={`Description for new skill in ${categoryName}`}
        placeholder="Description (optional)"
        className={`${inputClass} min-w-64 flex-1`}
        value={description}
        onChange={(e) => setDescription(e.target.value)}
      />
      <button type="submit" className={secondaryButton} disabled={create.isPending || name.trim() === ''}>
        Add skill
      </button>
      {create.isError && <ErrorText error={create.error} />}
    </form>
  )
}
