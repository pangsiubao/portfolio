import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import './styles/style.css'
import './styles/kaart.css'
import './styles/over-mij.css'
import './styles/weer.css'
import './styles/contact.css'
import './styles/app.css'
import App from './App.jsx'
import AuthProvider from './context/AuthProvider'

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <BrowserRouter>
      <AuthProvider>
        <App />
      </AuthProvider>
    </BrowserRouter>
  </StrictMode>,
)
