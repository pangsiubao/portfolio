// Zet een fout van de API om in een zin die een bezoeker begrijpt.
export function foutTekst(err) {
  switch (err?.status) {
    case 400:
      return 'Niet alles is goed ingevuld. Kijk de velden hieronder na.'
    case 401:
      return 'Je bent niet ingelogd (401). Log eerst in om dit te doen.'
    case 403:
      return 'Je bent ingelogd, maar je rol mag dit niet (403). Alleen een Editor of Admin mag projecten en blogs toevoegen, wijzigen of verwijderen.'
    case 404:
      return 'Dit item bestaat niet (meer) (404).'
    default:
      return 'Er ging iets mis. Probeer het later opnieuw.'
  }
}

// ASP.NET stuurt bij een 400 { errors: { Titel: ['...'], ... } } terug.
export function veldFouten(err) {
  return err?.status === 400 && err.data?.errors ? Object.values(err.data.errors).flat() : []
}
