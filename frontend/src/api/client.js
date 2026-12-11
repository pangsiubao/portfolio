export class ApiError extends Error {
  constructor(status, message, data) {
    super(message)
    this.status = status
    this.data = data // bijv. de validatiefouten die ASP.NET terugstuurt
  }
}

// Haalt een vers CSRF-token op. Het token hoort bij de gebruiker die nu ingelogd is,
// daarom vragen we het bij elk schrijfverzoek opnieuw op (dan klopt het ook na in- of uitloggen).
async function haalCsrfToken() {
  const res = await fetch('/api/auth/csrf', { credentials: 'include' })
  if (!res.ok) throw new ApiError(res.status, 'Kon geen CSRF-token ophalen', null)
  const data = await res.json()
  return data.token
}

export async function request(path, { method = 'GET', body, signal } = {}) {
  const headers = {}
  if (body) headers['Content-Type'] = 'application/json'
  if (method !== 'GET') headers['X-CSRF-TOKEN'] = await haalCsrfToken()

  const res = await fetch(`/api${path}`, {
    method,
    credentials: 'include',
    headers,
    body: body ? JSON.stringify(body) : undefined,
    signal,
  })

  if (!res.ok) {
    const tekst = await res.text()
    let data = null
    try {
      data = JSON.parse(tekst)
    } catch {
      // geen JSON in het antwoord, bijvoorbeeld bij een lege 401
    }
    throw new ApiError(res.status, tekst || res.statusText, data)
  }

  // 204 No Content of een leeg 200-antwoord: er is niets om te lezen
  const tekst = await res.text()
  return tekst ? JSON.parse(tekst) : null
}