import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router'
import { deleteProject, getProject } from '../api/projects'
import { foutTekst } from '../api/foutmelding'
import { useAuth } from '../context/auth'

export default function ProjectDetail() {
  const { id } = useParams()
  const { kanSchrijven } = useAuth()
  const navigate = useNavigate()
  const melding = useLocation().state?.melding // bijv. "Het project is gewijzigd."

  const [project, setProject] = useState(null)
  const [laden, setLaden] = useState(true)
  const [fout, setFout] = useState(null)
  const [verwijderFout, setVerwijderFout] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    getProject(id, controller.signal)
      .then((data) => setProject(data))
      .catch((err) => {
        if (err.name === 'AbortError') return
        if (err.status === 404) setFout('Dit project bestaat niet (meer).')
        else setFout('Het project kon niet geladen worden.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLaden(false)
      })

    return () => controller.abort()
  }, [id])

  async function handleVerwijderen() {
    // Bevestiging vóór verwijderen
    if (!window.confirm(`Weet je zeker dat je "${project.titel}" wilt verwijderen?`)) return

    try {
      await deleteProject(id)
      navigate('/projecten', { state: { melding: `"${project.titel}" is verwijderd.` } })
    } catch (err) {
      setVerwijderFout(foutTekst(err))
    }
  }

  if (laden) return <p className="container status" role="status">Project laden…</p>

  if (fout) {
    return (
      <section className="section container">
        <p className="status" role="alert">{fout}</p>
        <Link to="/projecten">← Terug naar projecten</Link>
      </section>
    )
  }

  return (
    <article className="section container detail">
      <Link to="/projecten">← Terug naar projecten</Link>
      {melding && <p className="melding" role="status">{melding}</p>}

      <h1>{project.titel}</h1>
      <p className="card-meta">
        {project.categorie} ·{' '}
        <time dateTime={project.datum}>
          {new Date(project.datum).toLocaleDateString('nl-NL')}
        </time>
      </p>
      <p>{project.beschrijving}</p>
      {project.gitHubUrl && (
        <p>
          <a href={project.gitHubUrl} target="_blank" rel="noreferrer">
            Bekijk op GitHub
          </a>
        </p>
      )}

      {kanSchrijven && (
        <div className="knoppen">
          <Link to={`/projecten/${id}/bewerken`} className="knop">Wijzigen</Link>{' '}
          <button type="button" onClick={handleVerwijderen}>Verwijderen</button>
        </div>
      )}
      {verwijderFout && <p role="alert">{verwijderFout}</p>}
    </article>
  )
}
