import { createBrowserRouter, RouterProvider } from 'react-router'
import { HealthStatus } from './features/health/HealthStatus'

function HomePage() {
  return (
    <main className="mx-auto max-w-3xl p-8">
      <h1 className="mb-4 text-2xl font-semibold">Skills Matrix</h1>
      <HealthStatus />
    </main>
  )
}

const router = createBrowserRouter([{ path: '/', element: <HomePage /> }])

export function App() {
  return <RouterProvider router={router} />
}
