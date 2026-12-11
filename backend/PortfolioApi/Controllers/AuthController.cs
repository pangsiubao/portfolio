using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Auth;
using PortfolioApi.Dtos;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    // UserManager en SignInManager komen via dependency injection (AddIdentity in Program.cs).
    public AuthController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

        // GET api/auth/csrf  -> geeft een CSRF-token voor de huidige gebruiker (ingelogd of niet).
    // Het token hoort bij wie er ingelogd is: na inloggen of uitloggen is een nieuw token nodig.
    [HttpGet("csrf")]
    public ActionResult<CsrfTokenDto> Csrf([FromServices] IAntiforgery antiforgery)
    {
        // Zet ook de bijbehorende (HttpOnly) cookie PortfolioCsrf in het antwoord.
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new CsrfTokenDto { Token = tokens.RequestToken! });
    }

    // POST api/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<GebruikerDto>> Register(RegistreerDto dto)
    {
        var gebruiker = new IdentityUser { UserName = dto.Email, Email = dto.Email };

        // UserManager hasht het wachtwoord en slaat de gebruiker op in AspNetUsers.
        var resultaat = await _userManager.CreateAsync(gebruiker, dto.Wachtwoord);
        if (!resultaat.Succeeded)
        {
            foreach (var fout in resultaat.Errors)
            {
                ModelState.AddModelError(fout.Code, fout.Description);
            }
            return ValidationProblem(ModelState); // 400
        }

        // Iedere nieuwe gebruiker krijgt de rol Gast.
        await _userManager.AddToRoleAsync(gebruiker, Rollen.Gast);

        return Ok(new GebruikerDto { Email = dto.Email, Rollen = new List<string> { Rollen.Gast } });
    }

    // POST api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<GebruikerDto>> Login(LoginDto dto)
    {
        // Controleert het wachtwoord en zet bij succes de authenticatiecookie in het antwoord.
        var resultaat = await _signInManager.PasswordSignInAsync(
            dto.Email, dto.Wachtwoord, isPersistent: false, lockoutOnFailure: true);

        if (!resultaat.Succeeded)
        {
            return Unauthorized(); // 401
        }

        var gebruiker = await _userManager.FindByNameAsync(dto.Email);
        var rollen = await _userManager.GetRolesAsync(gebruiker!);
        return Ok(new GebruikerDto { Email = dto.Email, Rollen = rollen.ToList() });
    }

    // POST api/auth/logout
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync(); // verwijdert de cookie
        return NoContent();
    }

    // GET api/auth/me  -> laat zien wie er volgens de cookie is ingelogd
    [Authorize]
    [HttpGet("me")]
    public ActionResult<GebruikerDto> Me()
    {
        return Ok(new GebruikerDto
        {
            Email = User.Identity!.Name!,
            // De rollen komen uit de cookie, niet uit de database.
            Rollen = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        });
    }
}