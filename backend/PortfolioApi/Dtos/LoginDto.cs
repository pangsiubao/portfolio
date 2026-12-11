using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos;

// Wat de API ontvangt bij inloggen.
public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Wachtwoord { get; set; } = string.Empty;
}