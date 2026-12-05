import { useEffect, useState } from 'react'
import { getProjects } from '../api/projects'
import ProjectCard from '../components/ProjectCard'

export default function Projecten() {
  const [projecten, setProjecten] = useState([])
  const [laden, setLaden] = useState(true)
  const [fout, setFout] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    getProjects(controller.signal)
      .then((data) => setProjecten(data))
      .catch((err) => {
        if (err.name !== 'AbortError') setFout('De projecten konden niet geladen worden.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLaden(false)
      })

    return () => controller.abort()
  }, [])

  return (
    <>
      <section className="hero">
        <h1>Projecten</h1>
      </section>
      <section className="section" aria-label="Projectenoverzicht">
        {laden && <p className="container status" role="status">Projecten laden…</p>}
        {fout && <p className="container status" role="alert">{fout}</p>}
        {!laden && !fout && projecten.length === 0 && (
          <p className="container status">Er zijn nog geen projecten.</p>
        )}
        <ul className="container card-grid">
          {projecten.map((project) => (
            <ProjectCard key={project.id} project={project} />
          ))}
        </ul>
      </section>
    </>
  )
}
