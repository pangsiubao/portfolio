import { NavLink, Outlet } from 'react-router'

export default function Layout() {
  return (
    <>
      <header>
        <NavLink to="/" className="logo">Tine Siu</NavLink>
        <nav className="nav-bar" aria-label="Hoofdmenu">
          <ul>
            <li><NavLink to="/" end>Wie ben ik</NavLink></li>
            <li><NavLink to="/projecten">Projecten</NavLink></li>
            <li><NavLink to="/blogs">Blogs</NavLink></li>
          </ul>
        </nav>
      </header>
      <main>
        <Outlet />
      </main>
      <footer>
        <p>© 2026 Tine Siu</p>
      </footer>
    </>
  )
}