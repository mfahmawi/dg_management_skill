// Development-only fake login (SPEC.md slice 2). The chosen employee id is kept in
// localStorage and sent as X-Dev-User on every API call. Replaced by Entra ID in slice 9.
const storageKey = 'skillsMatrix.devUserId'

export const devUserHeader = 'X-Dev-User'

export function getDevUserId(): number | null {
  const value = localStorage.getItem(storageKey)
  const id = value === null ? NaN : Number(value)
  return Number.isInteger(id) ? id : null
}

export function setDevUserId(id: number | null): void {
  if (id === null) {
    localStorage.removeItem(storageKey)
  } else {
    localStorage.setItem(storageKey, String(id))
  }
}
