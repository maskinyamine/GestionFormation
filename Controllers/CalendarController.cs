using System.Security.Claims;
using GestionFormation.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionFormation.Controllers;

[Authorize]
public class CalendarController : Controller
{
    private readonly ISeanceRepository _seanceRepository;
    private readonly IExamenRepository _examenRepository;
    private readonly ILogger<CalendarController> _logger;

    public CalendarController(
        ISeanceRepository seanceRepository,
        IExamenRepository examenRepository,
        ILogger<CalendarController> logger)
    {
        _seanceRepository = seanceRepository;
        _examenRepository = examenRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var roleClaim = User.FindFirst(ClaimTypes.Role);
        var role = roleClaim?.Value ?? "Apprenant";

        ViewBag.UserId = userId;
        ViewBag.Role = role;

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents(int userId, string role)
    {
        try
        {
            var events = new List<dynamic>();

            if (role == "Apprenant")
            {
                // Get sessions for this apprenant
                var seances = await _seanceRepository.GetByApprenantAsync(userId);
                foreach (var seance in seances)
                {
                    events.Add(new
                    {
                        id = $"seance-{seance.Id}",
                        title = $"📚 {seance.Titre} ({seance.NomModule})",
                        start = seance.Date.ToString("yyyy-MM-dd") + "T" + seance.HeureDebut.ToString(@"hh\:mm"),
                        end = seance.Date.ToString("yyyy-MM-dd") + "T" + seance.HeureFin.ToString(@"hh\:mm"),
                        backgroundColor = "#0d6efd",
                        borderColor = "#0d6efd",
                        extendedProps = new
                        {
                            type = "Seance",
                            salle = seance.Salle,
                            module = seance.NomModule,
                            description = seance.Description
                        }
                    });
                }

                // Get exams for this apprenant's formations
                var seancesForDates = await _seanceRepository.GetByApprenantAsync(userId);
                var examens = await _examenRepository.GetAllAsync();
                var apprenantExamens = examens.Where(e => 
                    seancesForDates.Any(s => s.ModuleId == e.ModuleId)).ToList();

                foreach (var examen in apprenantExamens)
                {
                    events.Add(new
                    {
                        id = $"examen-{examen.Id}",
                        title = $"📝 {examen.Titre} ({examen.Type})",
                        start = examen.Date.ToString("yyyy-MM-ddTHH:mm"),
                        backgroundColor = "#dc3545",
                        borderColor = "#dc3545",
                        extendedProps = new
                        {
                            type = "Examen",
                            typeExamen = examen.Type,
                            duree = examen.Duree,
                            module = examen.NomModule
                        }
                    });
                }
            }
            else if (role == "Formateur")
            {
                // Get sessions for this formateur
                var seances = await _seanceRepository.GetByFormateurAsync(userId);
                foreach (var seance in seances)
                {
                    events.Add(new
                    {
                        id = $"seance-{seance.Id}",
                        title = $"📚 {seance.Titre} ({seance.NomModule})",
                        start = seance.Date.ToString("yyyy-MM-dd") + "T" + seance.HeureDebut.ToString(@"hh\:mm"),
                        end = seance.Date.ToString("yyyy-MM-dd") + "T" + seance.HeureFin.ToString(@"hh\:mm"),
                        backgroundColor = "#0d6efd",
                        borderColor = "#0d6efd",
                        extendedProps = new
                        {
                            type = "Seance",
                            salle = seance.Salle,
                            module = seance.NomModule,
                            nbApprenants = seance.NbApprenants
                        }
                    });
                }
            }
            else if (role == "Admin")
            {
                // Get all sessions and exams
                var seances = await _seanceRepository.GetAllAsync();
                foreach (var seance in seances)
                {
                    events.Add(new
                    {
                        id = $"seance-{seance.Id}",
                        title = $"📚 {seance.Titre} ({seance.NomModule})",
                        start = seance.Date.ToString("yyyy-MM-dd") + "T" + seance.HeureDebut.ToString(@"hh\:mm"),
                        end = seance.Date.ToString("yyyy-MM-dd") + "T" + seance.HeureFin.ToString(@"hh\:mm"),
                        backgroundColor = "#0d6efd",
                        borderColor = "#0d6efd",
                        extendedProps = new
                        {
                            type = "Seance",
                            salle = seance.Salle,
                            module = seance.NomModule
                        }
                    });
                }

                var examens = await _examenRepository.GetAllAsync();
                foreach (var examen in examens)
                {
                    events.Add(new
                    {
                        id = $"examen-{examen.Id}",
                        title = $"📝 {examen.Titre} ({examen.Type})",
                        start = examen.Date.ToString("yyyy-MM-ddTHH:mm"),
                        backgroundColor = "#dc3545",
                        borderColor = "#dc3545",
                        extendedProps = new
                        {
                            type = "Examen",
                            typeExamen = examen.Type,
                            duree = examen.Duree
                        }
                    });
                }
            }

            return Json(events);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting calendar events");
            return Json(new List<dynamic>());
        }
    }
}
