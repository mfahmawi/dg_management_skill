import { useState } from 'react'
import type { Category, Skill } from '../../api/catalog'
import { useUpdateSkill } from '../../api/catalog'
import { ErrorText, inputClass, primaryButton, secondaryButton } from './ui'

export function SkillRow({ skill, categories }: { skill: Skill; categories: Category[] }) {
  const [editing, setEditing] = useState(false)
  const update = useUpdateSkill()

  if (editing) {
    return <EditSkillRow skill={skill} categories={categories} onDone={() => setEditing(false)} />
  }

  const toggle = () =>
    update.mutate({
      id: skill.id,
      categoryId: skill.categoryId,
      name: skill.name,
      description: skill.description,
      isActive: !skill.isActive,
    })

  return (
    <tr className={`border-t border-gray-100 ${skill.isActive ? '' : 'bg-gray-50 text-gray-400'}`}>
      <td className="w-1/4 p-3 font-medium">
        {skill.name}
        {!skill.isActive && <span className="ml-2 rounded bg-gray-200 px-1.5 text-xs text-gray-600">Hidden</span>}
      </td>
      <td className="p-3 text-gray-600">{skill.description}</td>
      <td className="w-48 p-3 text-right whitespace-nowrap">
        <button
          type="button"
          className={`${secondaryButton} mr-2`}
          onClick={() => setEditing(true)}
          aria-label={`Edit ${skill.name}`}
        >
          Edit
        </button>
        <button
          type="button"
          className={secondaryButton}
          onClick={toggle}
          disabled={update.isPending}
          aria-label={`${skill.isActive ? 'Hide' : 'Show'} ${skill.name}`}
        >
          {skill.isActive ? 'Hide' : 'Show'}
        </button>
        {update.isError && <ErrorText error={update.error} />}
      </td>
    </tr>
  )
}

function EditSkillRow({ skill, categories, onDone }: { skill: Skill; categories: Category[]; onDone: () => void }) {
  const [name, setName] = useState(skill.name)
  const [description, setDescription] = useState(skill.description ?? '')
  const [categoryId, setCategoryId] = useState(skill.categoryId)
  const update = useUpdateSkill()

  return (
    <tr className="border-t border-gray-100 bg-blue-50/40">
      <td colSpan={3} className="p-3">
        <form
          className="flex flex-wrap items-start gap-2"
          onSubmit={(e) => {
            e.preventDefault()
            update.mutate(
              { id: skill.id, categoryId, name, description: description || null, isActive: skill.isActive },
              { onSuccess: onDone },
            )
          }}
        >
          <input aria-label="Skill name" className={inputClass} value={name} onChange={(e) => setName(e.target.value)} />
          <input
            aria-label="Skill description"
            className={`${inputClass} min-w-64 flex-1`}
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
          <select
            aria-label="Skill category"
            className={inputClass}
            value={categoryId}
            onChange={(e) => setCategoryId(Number(e.target.value))}
          >
            {categories.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
          <button type="submit" className={primaryButton} disabled={update.isPending}>
            Save
          </button>
          <button type="button" className={secondaryButton} onClick={onDone}>
            Cancel
          </button>
          {update.isError && <ErrorText error={update.error} />}
        </form>
      </td>
    </tr>
  )
}
