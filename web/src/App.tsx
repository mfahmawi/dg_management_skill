import { createBrowserRouter, RouterProvider } from 'react-router'
import { UserPicker } from './features/auth/UserPicker'
import { HealthStatus } from './features/health/HealthStatus'

function HomePage() {
  return (
    <>
      <header className="border-b border-gray-200 bg-white">
        <div className="mx-auto flex max-w-3xl items-center justify-between p-4">
          <span className="font-semibold">Skills Matrix</span>
          <UserPicker />
        </div>
      </header>
      <main className="mx-auto max-w-3xl p-8">
        <h1 className="mb-4 text-2xl font-semibold">Skills Matrix</h1>
        <HealthStatus />
      </main>
    </>
  )
}

const router = createBrowserRouter([{ path: '/', element: <HomePage /> }])

export function App() {
  return <RouterProvider router={router} />
}
