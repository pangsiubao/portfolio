import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { registreer } from '../api/auth'
import { useAuth } from '../context/auth'

export default function Registreer() {
  const { inloggen } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [wachtwoord, setWachtwoord] = useState('')
  const [fouten, setFouten] = useState([])
  const [bezig, setBezig] = useState(false)

  async function handleSubmit(e) {
    e.preventDefault()
    setFouten([])
    setBezig(true)
    try {
      await registreer(email, wachtwoord)
      await inloggen(email, wachtwoord) // na registreren meteen inloggen
      navigate('/')
    } catch (err) {
      if (err.status === 400 && err.data?.errors) {
        // ASP.NET stuurt { errors: { Veld: ['melding', ...] } }
        setFouten(Object.values(err.data.errors).flat())
      } else {
        setFouten(['Registreren lukt nu niet. Probeer het later opnieuw.'])
      }
    } finally {
      setBezig(false)
    }
  }

  return (
    <section className="section container">
      <h1>Registreren</h1>
      <form className="formulier" onSubmit={handleSubmit} noValidate>
        <div className="veld">
          <label htmlFor="email">E-mailadres</label>
          <input
            id="email"
            type="email"
            autoComplete="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </div>
        <div className="veld">
          <label htmlFor="wachtwoord">Wachtwoord</label>
          <input
            id="wachtwoord"
            type="password"
            autoComplete="new-password"
            required
            minLength={8}
            aria-describedby="wachtwoord-hulp"
            value={wachtwoord}
            onChange={(e) => setWachtwoord(e.target.value)}
          />
          <p className="hint" id="wachtwoord-hulp">
            Minimaal 8 tekens, met een hoofdletter, een kleine letter, een cijfer en een leesteken.
          </p>
        </div>
        {fouten.length > 0 && (
          <ul role="alert">
            {fouten.map((fout) => (
              <li key={fout}>{fout}</li>
            ))}
          </ul>
        )}

        <button type="submit" disabled={bezig}>
          {bezig ? 'Bezig met registreren…' : 'Account maken'}
        </button>
      </form>
      <p>
        Al een account? <Link to="/login">Log hier in</Link>
      </p>
    </section>
  )
}
