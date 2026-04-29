using System.Security.Claims;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionFormation.Controllers;

[Authorize(Roles = "Formateur")]
public class FormateurController : Controller
{
    private readonly ISeanceRepository _seanceRepository;
    private readonly IAbsenceRepository _absenceRepository;
    private readonly INoteRepository _noteRepository;
    private readonly IExamenRepository _examenRepository;
    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly IInscriptionRepository _inscriptionRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly ILogger<FormateurController> _logger;

    public FormateurController(
        ISeanceRepository seanceRepository,
        IAbsenceRepository absenceRepository,
        INoteRepository noteRepository,
        IExamenRepository examenRepository,
        IUtilisateurRepository utilisateurRepository,
        IInscriptionRepository inscriptionRepository,
        IModuleRepository moduleRepository,
        ILogger<FormateurController> logger)
    {
        _seanceRepository = seanceRepository;
        _absenceRepository = absenceRepository;
        _noteRepository = noteRepository;
        _examenRepository = examenRepository;
        _utilisateurRepository = utilisateurRepository;
        _inscriptionRepository = inscriptionRepository;
        _moduleRepository = moduleRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var formateurId = GetCurrentUserId();
            var seances = await _seanceRepository.GetByFormateurAsync(formateurId);
            ViewBag.NbSeances = seances.Count();
            ViewBag.ProchainSeances = seances.Where(s => s.Date >= DateTime.Today).OrderBy(s => s.Date).Take(5).ToList();
            return View();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Formateur Index");
            return View();
        }
    }

    public async Task<IActionResult> Seances()
    {
        try
        {
            var formateurId = GetCurrentUserId();
            var seances = await _seanceRepository.GetByFormateurAsync(formateurId);
            return View(seances.OrderBy(s => s.Date));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seances");
            return View(new List<Seance>());
        }
    }

    public async Task<IActionResult> Absences(int seanceId)
    {
        try
        {
            var absences = await _absenceRepository.GetBySeanceAsync(seanceId);
            var seance = await _seanceRepository.GetByIdAsync(seanceId);
            ViewBag.Seance = seance;

            // Load all apprenants enrolled in this module's formation
            if (seance != null)
            {
                var module = await _moduleRepository.GetByIdAsync(seance.ModuleId);
                if (module != null)
                {
                    var inscriptions = await _inscriptionRepository.GetByFormationAsync(module.FormationId);
                    var apprenantIds = inscriptions.Where(i => i.Statut == "Validée").Select(i => i.ApprenantId).ToList();
                    var tousApprenants = await _utilisateurRepository.GetByRoleAsync("Apprenant");
                    ViewBag.Apprenants = tousApprenants.Where(a => apprenantIds.Contains(a.Id)).ToList();
                }
            }

            return View(absences);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting absences");
            return View(new List<Absence>());
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveAbsence(int seanceId, Dictionary<int, bool> absences)
    {
        try
        {
            foreach (var kvp in absences)
            {
                var absence = new Absence
                {
                    SeanceId = seanceId,
                    ApprenantId = kvp.Key,
                    Justifiee = false
                };
                await _absenceRepository.CreateAsync(absence);
            }
            TempData["Success"] = "Absences enregistrées";
            return RedirectToAction("Seances");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving absences");
            TempData["Error"] = "Erreur lors de l'enregistrement";
            return RedirectToAction("Absences", new { seanceId });
        }
    }

    public async Task<IActionResult> Notes(int examenId)
    {
        try
        {
            var notes = await _noteRepository.GetByExamenAsync(examenId);
            var notesList = notes.ToList();
            var examen = await _examenRepository.GetByIdAsync(examenId);
            ViewBag.Examen = examen;

            // Load apprenants who don't have a note yet
            if (examen != null)
            {
                var module = await _moduleRepository.GetByIdAsync(examen.ModuleId);
                if (module != null)
                {
                    var inscriptions = await _inscriptionRepository.GetByFormationAsync(module.FormationId);
                    var apprenantIds = inscriptions.Where(i => i.Statut == "Validée").Select(i => i.ApprenantId).ToList();
                    var notedApprenantIds = notesList.Select(n => n.ApprenantId).ToHashSet();
                    var tousApprenants = await _utilisateurRepository.GetByRoleAsync("Apprenant");
                    ViewBag.ApprenantsSansNote = tousApprenants
                        .Where(a => apprenantIds.Contains(a.Id) && !notedApprenantIds.Contains(a.Id))
                        .ToList();
                }
            }

            return View(notesList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting notes");
            return View(new List<Note>());
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveNote(Note note)
    {
        try
        {
            var existingNote = await _noteRepository.GetByIdAsync(note.Id);
            bool success;

            if (existingNote != null)
            {
                success = await _noteRepository.UpdateAsync(note);
            }
            else
            {
                var id = await _noteRepository.CreateAsync(note);
                success = id > 0;
            }

            if (success)
                TempData["Success"] = "Note enregistrée";
            else
                TempData["Error"] = "Erreur lors de l'enregistrement";

            return RedirectToAction("Notes", new { examenId = note.ExamenId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving note");
            TempData["Error"] = "Erreur serveur";
            return RedirectToAction("Notes", new { examenId = note.ExamenId });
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
