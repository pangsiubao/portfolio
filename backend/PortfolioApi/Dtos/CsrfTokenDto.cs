namespace PortfolioApi.Dtos;

// Antwoord van GET api/auth/csrf. De frontend stuurt Token mee in de header X-CSRF-TOKEN.
public class CsrfTokenDto
{
    public string Token { get; set; } = "";
}