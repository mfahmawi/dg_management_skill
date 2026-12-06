import { useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useDevUsers, useMe } from '../../api/auth'
import { getDevUserId, setDevUserId } from '../../api/devUser'

/** Development-only fake login: pick a seeded employee to act as. */
export function UserPicker() {
  const queryClient = useQueryClient()
  const [userId, setUserId] = useState<number | null>(getDevUserId)
  const users = useDevUsers()
  const me = useMe()

  function choose(value: string) {
    const id = value === '' ? null : Number(value)
    setDevUserId(id)
    setUserId(id)
    // Drop the previous user's data so it is never shown to the next one, then reload as the new user.
    void queryClient.resetQueries({ predicate: (q) => q.queryKey[0] !== 'dev-auth' })
  }

  if (users.isError) {
    return <p className="text-sm text-red-600">Dev login unavailable</p>
  }

  return (
    <div className="flex items-center gap-3 text-sm">
      <label htmlFor="dev-user" className="text-gray-600">
        Signed in as
      </label>
      <select
        id="dev-user"
        className="rounded border border-gray-300 px-2 py-1"
        value={userId ?? ''}
        onChange={(e) => choose(e.target.value)}
        disabled={users.isPending}
      >
        <option value="">Nobody</option>
        {users.data?.map((u) => (
          <option key={u.id} value={u.id}>
            {u.fullName} ({u.roles.join(', ')})
          </option>
        ))}
      </select>
      {me.data && <span className="text-gray-600">Roles: {me.data.roles.join(', ')}</span>}
      {me.isError && <span className="text-red-600">Login failed, pick another user</span>}
    </div>
  )
}
