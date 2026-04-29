using System.Security.Claims;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using GestionFormation.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace GestionFormation.Controllers;

public class AccountController : Controller
{
    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IUtilisateurRepository utilisateurRepository, ILogger<AccountController> logger)
    {
        _utilisateurRepository = utilisateurRepository;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            return role switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Formateur" => RedirectToAction("Index", "Formateur"),
                "Apprenant" => RedirectToAction("Index", "Apprenant"),
                _ => RedirectToAction("Login")
            };
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "Email et mot de passe requis");
            return View();
        }

        try
        {
            var utilisateur = await _utilisateurRepository.GetByEmailAsync(email);

            if (utilisateur == null)
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
                return View();
            }

            if (!utilisateur.Actif)
            {
                ModelState.AddModelError("", "Compte désactivé");
                return View();
            }

            if (!PasswordHelper.VerifyPassword(password, utilisateur.PasswordHash))
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
                return View();
            }

            // Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
                new Claim(ClaimTypes.Email, utilisateur.Email),
                new Claim(ClaimTypes.Name, utilisateur.NomComplet),
                new Claim(ClaimTypes.Role, utilisateur.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            _logger.LogInformation($"User {email} logged in successfully");

            // Redirect based on role
            return utilisateur.Role switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Formateur" => RedirectToAction("Index", "Formateur"),
                "Apprenant" => RedirectToAction("Index", "Apprenant"),
                _ => RedirectToAction("Index", "Home")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            ModelState.AddModelError("", "Une erreur est survenue lors de la connexion");
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        _logger.LogInformation("User logged out");
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
