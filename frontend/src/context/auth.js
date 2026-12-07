import { createContext, useContext } from 'react'

export const AuthContext = createContext(null)

// Gebruik in elk component: const { gebruiker, kanSchrijven } = useAuth()
export function useAuth() {
  return useContext(AuthContext)
}
