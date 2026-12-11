namespace PortfolioApi.Dtos;

// Wat de API terugstuurt over een gebruiker. Nooit het wachtwoord(hash)!
public class GebruikerDto
{
    public string Email { get; set; } = string.Empty;
    public List<string> Rollen { get; set; } = new();
}