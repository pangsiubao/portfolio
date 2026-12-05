import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router'
import { getBlogpost } from '../api/blogposts'

export default function BlogDetail() {
  const { id } = useParams()
  const [blogPost, setBlogPost] = useState(null)
  const [laden, setLaden] = useState(true)
  const [fout, setFout] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    getBlogpost(id, controller.signal)
      .then((data) => setBlogPost(data))
      .catch((err) => {
        if (err.name === 'AbortError') return
        if (err.status === 404) setFout('Deze blog bestaat niet (meer).')
        else setFout('De blog kon niet geladen worden.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLaden(false)
      })

    return () => controller.abort()
  }, [id])

  if (laden) return <p className="container status" role="status">Blog laden…</p>

  if (fout) {
    return (
      <section className="section container">
        <p className="status" role="alert">{fout}</p>
        <Link to="/blogs">← Terug naar blogs</Link>
      </section>
    )
  }

  return (
    <article className="section container">
      <Link to="/blogs">← Terug naar blogs</Link>
      <h1>{blogPost.titel}</h1>
      <p className="card-meta">
        <time dateTime={blogPost.publicatiedatum}>
          {new Date(blogPost.publicatiedatum).toLocaleDateString('nl-NL')}
        </time>
      </p>
      <p style={{ whiteSpace: 'pre-line' }}>{blogPost.inhoud}</p>
    </article>
  )
}
