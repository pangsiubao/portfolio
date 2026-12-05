import { Link } from 'react-router'

export default function BlogPostCard({ blogPost }) {
  return (
    <li>
      <article className="card">
        <h2>
          <Link to={`/blogs/${blogPost.id}`}>{blogPost.titel}</Link>
        </h2>
        <p>{blogPost.inhoud.slice(0, 150)}…</p>
        <footer className="card-meta">
          <time dateTime={blogPost.publicatiedatum}>
            {new Date(blogPost.publicatiedatum).toLocaleDateString('nl-NL')}
          </time>
        </footer>
      </article>
    </li>
  )
}
