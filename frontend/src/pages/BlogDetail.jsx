import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router'
import { deleteBlogpost, getBlogpost } from '../api/blogposts'
import { foutTekst } from '../api/foutmelding'
import { useAuth } from '../context/auth'

export default function BlogDetail() {
  const { id } = useParams()
  const { kanSchrijven } = useAuth()
  const navigate = useNavigate()
  const melding = useLocation().state?.melding

  const [blogPost, setBlogPost] = useState(null)
  const [laden, setLaden] = useState(true)
  const [fout, setFout] = useState(null)
  const [verwijderFout, setVerwijderFout] = useState(null)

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

  async function handleVerwijderen() {
    if (!window.confirm(`Weet je zeker dat je "${blogPost.titel}" wilt verwijderen?`)) return

    try {
      await deleteBlogpost(id)
      navigate('/blogs', { state: { melding: `"${blogPost.titel}" is verwijderd.` } })
    } catch (err) {
      setVerwijderFout(foutTekst(err))
    }
  }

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
    <article className="section container detail">
      <Link to="/blogs">← Terug naar blogs</Link>
      {melding && <p className="melding" role="status">{melding}</p>}

      <h1>{blogPost.titel}</h1>
      <p className="card-meta">
        <time dateTime={blogPost.publicatiedatum}>
          {new Date(blogPost.publicatiedatum).toLocaleDateString('nl-NL')}
        </time>
      </p>
      <p style={{ whiteSpace: 'pre-line' }}>{blogPost.inhoud}</p>

      {kanSchrijven && (
        <div className="knoppen">
          <Link to={`/blogs/${id}/bewerken`} className="knop">Wijzigen</Link>{' '}
          <button type="button" onClick={handleVerwijderen}>Verwijderen</button>
        </div>
      )}
      {verwijderFout && <p role="alert">{verwijderFout}</p>}
    </article>
  )
}
