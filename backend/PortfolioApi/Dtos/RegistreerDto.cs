using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Dtos;

// Wat de API ontvangt bij registreren.
public class RegistreerDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Wachtwoord { get; set; } = string.Empty;
}