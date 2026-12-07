import { useState } from 'react'
import { createProject } from '../api/projects'
import { foutTekst } from '../api/foutmelding'
import { useAuth } from '../context/auth'

// Laat zien wat de API zegt als je een beveiligde route aanroept.
// Niet ingelogd -> 401, Gast -> 403, Editor/Admin -> 400 (het lege project wordt afgekeurd, er wordt niets opgeslagen).
export default function Rechten() {
  const { gebruiker } = useAuth()
  const [uitkomst, setUitkomst] = useState(null)

  async function probeer() {
    setUitkomst(null)
    try {
      await createProject({}) // leeg project, alleen om de rechten te testen
      setUitkomst('De API accepteerde het verzoek.')
    } catch (err) {
      setUitkomst(err.status === 400
        ? 'Status 400: je mag schrijven (Editor of Admin), maar het lege project is afgekeurd. Er is niets opgeslagen.'
        : `Status ${err.status}: ${foutTekst(err)}`)
    }
  }

  return (
    <section className="section container detail rechten">
      <h1>Rechten testen</h1>
      <p>
        Je bent nu:{' '}
        <strong>{gebruiker ? `${gebruiker.email} (${gebruiker.rollen.join(', ')})` : 'niet ingelogd'}</strong>
      </p>
      <p>
        Deze knop stuurt een leeg project naar <code>POST /api/projects</code>, een route die alleen
        Editor en Admin mogen gebruiken. De API controleert zelf je rol.
      </p>
      <button type="button" onClick={probeer}>Probeer een project toe te voegen</button>
      {uitkomst && <p role="alert">{uitkomst}</p>}
    </section>
  )
}
