import { useHealth } from '../../api/health'

export function HealthStatus() {
  const { data, isPending, isError } = useHealth()

  if (isPending) {
    return <p className="text-gray-500">Checking API…</p>
  }

  if (isError) {
    return <p className="font-medium text-red-600">API: unreachable</p>
  }

  return <p className="font-medium text-green-700">API: {data.status}</p>
}
