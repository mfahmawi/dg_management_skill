export const inputClass = 'rounded border border-gray-300 px-2 py-1 text-sm'
export const primaryButton =
  'rounded bg-blue-700 px-3 py-1 text-sm font-medium text-white hover:bg-blue-800 disabled:opacity-50'
export const secondaryButton =
  'rounded border border-gray-300 px-3 py-1 text-sm text-gray-700 hover:bg-gray-50 disabled:opacity-50'
export const dangerButton =
  'rounded border border-red-300 px-3 py-1 text-sm text-red-700 hover:bg-red-50 disabled:opacity-50'

export function ErrorText({ error }: { error: Error | null }) {
  if (!error) {
    return null
  }
  return (
    <p role="alert" className="w-full text-sm text-red-600">
      {error.message}
    </p>
  )
}
