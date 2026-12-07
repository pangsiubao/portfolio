import { useEffect, useState } from 'react'
import { getMe, login, logout } from '../api/auth'
import { AuthContext } from './auth'

export default function AuthProvider({ children }) {
  const [gebruiker, setGebruiker] = useState(null) // { email, rollen } of null
  const [bezig, setBezig] = useState(true)

  // Bij het starten van de app: vraag de API wie er volgens de cookie is ingelogd.
  useEffect(() => {
    const controller = new AbortController()

    getMe(controller.signal)
      .then((data) => setGebruiker(data))
      .catch(() => setGebruiker(null)) // 401 = niet ingelogd, dat is geen fout
      .finally(() => {
        if (!controller.signal.aborted) setBezig(false)
      })

    return () => controller.abort()
  }, [])

  async function inloggen(email, wachtwoord) {
    const data = await login(email, wachtwoord)
    setGebruiker(data)
  }

  async function uitloggen() {
    await logout()
    setGebruiker(null)
  }

  const kanSchrijven =
    gebruiker?.rollen.some((rol) => rol === 'Editor' || rol === 'Admin') ?? false

  return (
    <AuthContext.Provider value={{ gebruiker, bezig, kanSchrijven, inloggen, uitloggen }}>
      {children}
    </AuthContext.Provider>
  )
}
