import { Link } from 'react-router'

export default function ProjectCard({ project }) {
  return (
    <li>
      <article className="card">
        <h2>
          <Link to={`/projecten/${project.id}`}>{project.titel}</Link>
        </h2>
        <p>{project.beschrijving}</p>
        <footer className="card-meta">
          {project.categorie} ·{' '}
          <time dateTime={project.datum}>{new Date(project.datum).getFullYear()}</time>
        </footer>
      </article>
    </li>
  )
}
