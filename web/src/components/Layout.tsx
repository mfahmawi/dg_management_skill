import { NavLink, Outlet } from 'react-router'
import { hasRole, useMe } from '../api/auth'
import { UserPicker } from '../features/auth/UserPicker'

function navClass({ isActive }: { isActive: boolean }) {
  return isActive ? 'font-semibold text-gray-900' : 'text-gray-600 hover:text-gray-900'
}

export function Layout() {
  const me = useMe()

  return (
    <>
      <header className="border-b border-gray-200 bg-white">
        <div className="mx-auto flex max-w-5xl items-center justify-between gap-6 p-4">
          <nav className="flex items-center gap-5 text-sm">
            <span className="text-base font-semibold">Skills Matrix</span>
            <NavLink to="/" end className={navClass}>
              Home
            </NavLink>
            {hasRole(me.data, 'Admin') && (
              <NavLink to="/admin/catalog" className={navClass}>
                Catalog
              </NavLink>
            )}
          </nav>
          <UserPicker />
        </div>
      </header>
      <main className="mx-auto max-w-5xl p-6">
        <Outlet />
      </main>
    </>
  )
}
