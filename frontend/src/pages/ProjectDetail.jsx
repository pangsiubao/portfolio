import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { getProject } from '../api/projects'

export default function ProjectDetail() {
  const { id } = useParams()
  const [project, setProject] = useState(null)
  const [laden, setLaden] = useState(true)
  const [fout, setFout] = useState(null)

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
    <article className="section container">
      <Link to="/projecten">← Terug naar projecten</Link>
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
    </article>
  )
}
