using System.Security.Claims;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionFormation.Controllers;

[Authorize(Roles = "Apprenant")]
public class ApprenantController : Controller
{
    private readonly ISeanceRepository _seanceRepository;
    private readonly INoteRepository _noteRepository;
    private readonly IAbsenceRepository _absenceRepository;
    private readonly IInscriptionRepository _inscriptionRepository;
    private readonly IExamenRepository _examenRepository;
    private readonly ILogger<ApprenantController> _logger;

    public ApprenantController(
        ISeanceRepository seanceRepository,
        INoteRepository noteRepository,
        IAbsenceRepository absenceRepository,
        IInscriptionRepository inscriptionRepository,
        IExamenRepository examenRepository,
        ILogger<ApprenantController> logger)
    {
        _seanceRepository = seanceRepository;
        _noteRepository = noteRepository;
        _absenceRepository = absenceRepository;
        _inscriptionRepository = inscriptionRepository;
        _examenRepository = examenRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var apprenantId = GetCurrentUserId();

            // Prochaines séances
            var seances = await _seanceRepository.GetByApprenantAsync(apprenantId);
            var prochainSeances = seances
                .Where(s => s.Date >= DateTime.Today)
                .OrderBy(s => s.Date)
                .Take(5)
                .ToList();

            // Absences
            var absences = await _absenceRepository.GetByApprenantAsync(apprenantId);
            var nbAbsences = absences.Count();
            var nbAbsencesNonJustifiees = absences.Count(a => !a.Justifiee);

            // Notes
            var notes = await _noteRepository.GetByApprenantAsync(apprenantId);
            var moyenneGenerale = notes.Any() ? notes.Average(n => (double)n.Valeur) : 0;

            // Inscriptions
            var inscriptions = await _inscriptionRepository.GetByApprenantAsync(apprenantId);

            ViewBag.NbSeances = seances.Count();
            ViewBag.ProchainSeances = prochainSeances;
            ViewBag.NbAbsences = nbAbsences;
            ViewBag.NbAbsencesNonJustifiees = nbAbsencesNonJustifiees;
            ViewBag.AbsencesCritiques = nbAbsencesNonJustifiees > 3;
            ViewBag.MoyenneGenerale = Math.Round(moyenneGenerale, 2);
            ViewBag.NbNotes = notes.Count();
            ViewBag.NbInscriptions = inscriptions.Count(i => i.Statut == "Validée");

            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Apprenant Index");
            return View();
        }
    }

    public async Task<IActionResult> Notes()
    {
        try
        {
            var apprenantId = GetCurrentUserId();
            var notes = await _noteRepository.GetByApprenantAsync(apprenantId);
            var notesList = notes.ToList();

            var moyenneGenerale = notesList.Any() ? notesList.Average(n => (double)n.Valeur) : 0;
            ViewBag.MoyenneGenerale = Math.Round(moyenneGenerale, 2);

            return View(notesList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting notes for apprenant");
            return View(new List<Note>());
        }
    }

    public async Task<IActionResult> Absences()
    {
        try
        {
            var apprenantId = GetCurrentUserId();
            var absences = await _absenceRepository.GetByApprenantAsync(apprenantId);
            var absencesList = absences.ToList();

            var nbNonJustifiees = absencesList.Count(a => !a.Justifiee);
            ViewBag.NbNonJustifiees = nbNonJustifiees;
            ViewBag.AbsencesCritiques = nbNonJustifiees > 3;
            ViewBag.NbTotal = absencesList.Count;

            return View(absencesList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting absences for apprenant");
            return View(new List<Absence>());
        }
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (int.TryParse(userIdClaim?.Value, out var userId))
            return userId;
        return 0;
    }
}
