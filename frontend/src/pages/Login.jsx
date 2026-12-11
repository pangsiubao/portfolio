import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { useAuth } from '../context/auth'

export default function Login() {
  const { inloggen } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [wachtwoord, setWachtwoord] = useState('')
  const [fout, setFout] = useState(null)
  const [bezig, setBezig] = useState(false)

  async function handleSubmit(e) {
    e.preventDefault()
    setFout(null)
    setBezig(true)
    try {
      await inloggen(email, wachtwoord)
      navigate('/')
    } catch (err) {
      if (err.status === 401) setFout('Je e-mailadres of wachtwoord klopt niet.')
      else if (err.status === 400) setFout('Vul een geldig e-mailadres en een wachtwoord in.')
      else setFout('Inloggen lukt nu niet. Probeer het later opnieuw.')
    } finally {
      setBezig(false)
    }
  }

  return (
    <section className="section container">
      <h1>Inloggen</h1>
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
            autoComplete="current-password"
            required
            value={wachtwoord}
            onChange={(e) => setWachtwoord(e.target.value)}
          />
        </div>
        {fout && <p role="alert">{fout}</p>}

        <button type="submit" disabled={bezig}>
          {bezig ? 'Bezig met inloggen…' : 'Inloggen'}
        </button>
      </form>
      <p>
        Nog geen account? <Link to="/registreer">Registreer hier</Link>
      </p>
    </section>
  )
}
