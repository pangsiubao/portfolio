import { Routes, Route } from 'react-router'
import Layout from './components/Layout'
import Home from './pages/Home'
import Projecten from './pages/Projecten'
import Blogs from './pages/Blogs'
import NietGevonden from './pages/NietGevonden'
import ProjectDetail from './pages/ProjectDetail'
import BlogDetail from './pages/BlogDetail'
import Login from './pages/Login'
import Registreer from './pages/Registreer'
import ProjectFormulier from './pages/ProjectFormulier'
import BlogFormulier from './pages/BlogFormulier'
import Rechten from './pages/Rechten'

export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<Home />} />
        <Route path="/projecten" element={<Projecten />} />
        <Route path="/projecten/nieuw" element={<ProjectFormulier />} />
        <Route path="/projecten/:id" element={<ProjectDetail />} />
        <Route path="/projecten/:id/bewerken" element={<ProjectFormulier />} />
        <Route path="/blogs" element={<Blogs />} />
        <Route path="/blogs/nieuw" element={<BlogFormulier />} />
        <Route path="/blogs/:id" element={<BlogDetail />} />
        <Route path="/blogs/:id/bewerken" element={<BlogFormulier />} />
        <Route path="/rechten" element={<Rechten />} />
        <Route path="/login" element={<Login />} />
        <Route path="/registreer" element={<Registreer />} />
        <Route path="*" element={<NietGevonden />} />
      </Route>
    </Routes>
  )
}
