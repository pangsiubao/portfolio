import { NavLink, Outlet, useNavigate } from 'react-router'
import { useAuth } from '../context/auth'

export default function Layout() {
  const { gebruiker, bezig, uitloggen } = useAuth()
  const navigate = useNavigate()

  async function handleUitloggen() {
    await uitloggen()
    navigate('/')
  }

  return (
    <>
      <header>
        <NavLink to="/" className="logo">Tine Siu</NavLink>
        <nav className="nav-bar" aria-label="Hoofdmenu">
          <ul>
            <li><NavLink to="/" end>Wie ben ik</NavLink></li>
            <li><NavLink to="/projecten">Projecten</NavLink></li>
            <li><NavLink to="/blogs">Blogs</NavLink></li>
            <li><NavLink to="/rechten">Rechten testen</NavLink></li>
            {!bezig && !gebruiker && (
              <>
                <li><NavLink to="/login">Inloggen</NavLink></li>
                <li><NavLink to="/registreer">Registreren</NavLink></li>
              </>
            )}
            {gebruiker && (
              <li>
                <span className="gebruiker">
                  {gebruiker.email} ({gebruiker.rollen.join(', ')})
                </span>{' '}
                <button type="button" onClick={handleUitloggen}>Uitloggen</button>
              </li>
            )}
          </ul>
        </nav>
      </header>
      <main>
        <Outlet />
      </main>
      <footer>
        <p>© 2026 Tine Siu · Gepubliceerd met GitHub Actions op Azure</p>
      </footer>
    </>
  )
}
