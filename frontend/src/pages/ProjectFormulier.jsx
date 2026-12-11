import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { createProject, getProject, updateProject } from '../api/projects'
import { foutTekst, veldFouten } from '../api/foutmelding'
import { useAuth } from '../context/auth'

const leegProject = { titel: '', beschrijving: '', categorie: '', gitHubUrl: '', datum: '' }

// Eén formulier voor toevoegen (/projecten/nieuw) en wijzigen (/projecten/:id/bewerken).
export default function ProjectFormulier() {
  const { id } = useParams()
  const isBewerken = Boolean(id)
  const { kanSchrijven } = useAuth()
  const navigate = useNavigate()

  const [waarden, setWaarden] = useState(leegProject)
  const [laden, setLaden] = useState(isBewerken)
  const [fout, setFout] = useState(null)
  const [fouten, setFouten] = useState([])
  const [bezig, setBezig] = useState(false)

  // Bij wijzigen: haal het bestaande project op en vul het formulier.
  useEffect(() => {
    if (!isBewerken) return
    const controller = new AbortController()

    getProject(id, controller.signal)
      .then((p) =>
        setWaarden({
          titel: p.titel,
          beschrijving: p.beschrijving,
          categorie: p.categorie,
          gitHubUrl: p.gitHubUrl ?? '',
          datum: p.datum.slice(0, 10), // "2026-12-07T00:00:00" -> "2026-12-07"
        }),
      )
      .catch((err) => {
        if (err.name !== 'AbortError') setFout(foutTekst(err))
      })
      .finally(() => {
        if (!controller.signal.aborted) setLaden(false)
      })

    return () => controller.abort()
  }, [id, isBewerken])

  function wijzig(e) {
    setWaarden({ ...waarden, [e.target.name]: e.target.value })
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setFout(null)
    setFouten([])
    setBezig(true)

    const data = {
      ...waarden,
      gitHubUrl: waarden.gitHubUrl || null, // leeg veld -> null, anders keurt [Url] het af
      datum: waarden.datum || new Date().toISOString().slice(0, 10),
    }

    try {
      if (isBewerken) {
        await updateProject(id, data)
        navigate(`/projecten/${id}`, { state: { melding: 'Het project is gewijzigd.' } })
      } else {
        const nieuw = await createProject(data)
        navigate(`/projecten/${nieuw.id}`, { state: { melding: 'Het project is toegevoegd.' } })
      }
    } catch (err) {
      setFout(foutTekst(err))
      setFouten(veldFouten(err))
    } finally {
      setBezig(false)
    }
  }

  if (!kanSchrijven) {
    return (
      <section className="section container">
        <p role="alert">Alleen een Editor of Admin kan projecten toevoegen of wijzigen.</p>
        <Link to="/projecten">← Terug naar projecten</Link>
      </section>
    )
  }

  if (laden) return <p className="container status" role="status">Project laden…</p>

  return (
    <section className="section container">
      <h1>{isBewerken ? 'Project wijzigen' : 'Nieuw project'}</h1>

      <form className="formulier" onSubmit={handleSubmit} noValidate>
        <div className="veld">
          <label htmlFor="titel">Titel</label>
          <input id="titel" name="titel" required maxLength={100} value={waarden.titel} onChange={wijzig} />
        </div>
        <div className="veld">
          <label htmlFor="beschrijving">Beschrijving</label>
          <textarea id="beschrijving" name="beschrijving" required rows={5} value={waarden.beschrijving} onChange={wijzig} />
        </div>
        <div className="veld">
          <label htmlFor="categorie">Categorie</label>
          <input id="categorie" name="categorie" required value={waarden.categorie} onChange={wijzig} />
        </div>
        <div className="veld">
          <label htmlFor="gitHubUrl">GitHub-link (optioneel)</label>
          <input id="gitHubUrl" name="gitHubUrl" type="url" value={waarden.gitHubUrl} onChange={wijzig} />
        </div>
        <div className="veld">
          <label htmlFor="datum">Datum</label>
          <input id="datum" name="datum" type="date" value={waarden.datum} onChange={wijzig} />
        </div>
        {fout && (
          <div role="alert">
            <p>{fout}</p>
            {fouten.length > 0 && (
              <ul>
                {fouten.map((f) => (
                  <li key={f}>{f}</li>
                ))}
              </ul>
            )}
          </div>
        )}

        <button type="submit" disabled={bezig}>
          {bezig ? 'Bezig met opslaan…' : 'Opslaan'}
        </button>{' '}
        <Link to={isBewerken ? `/projecten/${id}` : '/projecten'}>Annuleren</Link>
      </form>
    </section>
  )
}
