import { request } from './client'

export const getMe = (signal) => request('/auth/me', { signal })
export const login = (email, wachtwoord) =>
  request('/auth/login', { method: 'POST', body: { email, wachtwoord } })
export const registreer = (email, wachtwoord) =>
  request('/auth/register', { method: 'POST', body: { email, wachtwoord } })
export const logout = () => request('/auth/logout', { method: 'POST' })
