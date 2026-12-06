import { createBrowserRouter, RouterProvider } from 'react-router'
import { Layout } from './components/Layout'
import { CatalogPage } from './features/catalog/CatalogPage'
import { HealthStatus } from './features/health/HealthStatus'

function HomePage() {
  return (
    <>
      <h1 className="mb-4 text-2xl font-semibold">Skills Matrix</h1>
      <HealthStatus />
    </>
  )
}

const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      { path: '/', element: <HomePage /> },
      { path: '/admin/catalog', element: <CatalogPage /> },
    ],
  },
])

export function App() {
  return <RouterProvider router={router} />
}
