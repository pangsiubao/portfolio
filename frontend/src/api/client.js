export class ApiError extends Error {
  constructor(status, message, data) {
    super(message)
    this.status = status
    this.data = data // bijv. de validatiefouten die ASP.NET terugstuurt
  }
}

export async function request(path, { method = 'GET', body, signal } = {}) {
  const res = await fetch(`/api${path}`, {
    method,
    credentials: 'include',
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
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
