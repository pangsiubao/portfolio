import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { createBlogpost, getBlogpost, updateBlogpost } from '../api/blogposts'
import { foutTekst, veldFouten } from '../api/foutmelding'
import { useAuth } from '../context/auth'

const legeBlog = { titel: '', inhoud: '', publicatiedatum: '' }

// Eén formulier voor toevoegen (/blogs/nieuw) en wijzigen (/blogs/:id/bewerken).
export default function BlogFormulier() {
  const { id } = useParams()
  const isBewerken = Boolean(id)
  const { kanSchrijven } = useAuth()
  const navigate = useNavigate()

  const [waarden, setWaarden] = useState(legeBlog)
  const [laden, setLaden] = useState(isBewerken)
  const [fout, setFout] = useState(null)
  const [fouten, setFouten] = useState([])
  const [bezig, setBezig] = useState(false)

  useEffect(() => {
    if (!isBewerken) return
    const controller = new AbortController()

    getBlogpost(id, controller.signal)
      .then((b) =>
        setWaarden({
          titel: b.titel,
          inhoud: b.inhoud,
          publicatiedatum: b.publicatiedatum.slice(0, 10),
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
      publicatiedatum: waarden.publicatiedatum || new Date().toISOString().slice(0, 10),
    }

    try {
      if (isBewerken) {
        await updateBlogpost(id, data)
        navigate(`/blogs/${id}`, { state: { melding: 'De blog is gewijzigd.' } })
      } else {
        const nieuw = await createBlogpost(data)
        navigate(`/blogs/${nieuw.id}`, { state: { melding: 'De blog is toegevoegd.' } })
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
        <p role="alert">Alleen een Editor of Admin kan blogs toevoegen of wijzigen.</p>
        <Link to="/blogs">← Terug naar blogs</Link>
      </section>
    )
  }

  if (laden) return <p className="container status" role="status">Blog laden…</p>

  return (
    <section className="section container">
      <h1>{isBewerken ? 'Blog wijzigen' : 'Nieuwe blog'}</h1>

      <form className="formulier" onSubmit={handleSubmit} noValidate>
        <div className="veld">
          <label htmlFor="titel">Titel</label>
          <input id="titel" name="titel" required maxLength={100} value={waarden.titel} onChange={wijzig} />
        </div>
        <div className="veld">
          <label htmlFor="inhoud">Inhoud</label>
          <textarea id="inhoud" name="inhoud" required rows={10} value={waarden.inhoud} onChange={wijzig} />
        </div>
        <div className="veld">
          <label htmlFor="publicatiedatum">Publicatiedatum</label>
          <input
            id="publicatiedatum"
            name="publicatiedatum"
            type="date"
            value={waarden.publicatiedatum}
            onChange={wijzig}
          />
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
        <Link to={isBewerken ? `/blogs/${id}` : '/blogs'}>Annuleren</Link>
      </form>
    </section>
  )
}
