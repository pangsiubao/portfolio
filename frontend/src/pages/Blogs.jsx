import { useEffect, useState } from 'react'
import { getBlogposts } from '../api/blogposts'
import BlogPostCard from '../components/BlogPostCard'

export default function Blogs() {
  const [blogPosts, setBlogPosts] = useState([])
  const [laden, setLaden] = useState(true)
  const [fout, setFout] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    getBlogposts(controller.signal)
      .then((data) => setBlogPosts(data))
      .catch((err) => {
        if (err.name !== 'AbortError') setFout('De blogs konden niet geladen worden.')
      })
      .finally(() => {
        if (!controller.signal.aborted) setLaden(false)
      })

    return () => controller.abort()
  }, [])

  return (
    <>
      <section className="hero">
        <h1>Blogs</h1>
      </section>
      <section className="section" aria-label="Blogoverzicht">
        {laden && <p className="container status" role="status">Blogs laden…</p>}
        {fout && <p className="container status" role="alert">{fout}</p>}
        {!laden && !fout && blogPosts.length === 0 && (
          <p className="container status">Er zijn nog geen blogs.</p>
        )}
        <ul className="container card-grid">
          {blogPosts.map((post) => (
            <BlogPostCard key={post.id} blogPost={post} />
          ))}
        </ul>
      </section>
    </>
  )
}
