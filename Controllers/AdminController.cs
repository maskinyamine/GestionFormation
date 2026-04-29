using System.Security.Claims;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionFormation.Utilities;

namespace GestionFormation.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IFormationRepository _formationRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly ISeanceRepository _seanceRepository;
    private readonly IExamenRepository _examenRepository;
    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly IInscriptionRepository _inscriptionRepository;
    private readonly IAbsenceRepository _absenceRepository;
    private readonly INoteRepository _noteRepository;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IFormationRepository formationRepository,
        IModuleRepository moduleRepository,
        ISeanceRepository seanceRepository,
        IExamenRepository examenRepository,
        IUtilisateurRepository utilisateurRepository,
        IInscriptionRepository inscriptionRepository,
        IAbsenceRepository absenceRepository,
        INoteRepository noteRepository,
        ILogger<AdminController> logger)
    {
        _formationRepository = formationRepository;
        _moduleRepository = moduleRepository;
        _seanceRepository = seanceRepository;
        _examenRepository = examenRepository;
        _utilisateurRepository = utilisateurRepository;
        _inscriptionRepository = inscriptionRepository;
        _absenceRepository = absenceRepository;
        _noteRepository = noteRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var formations = await _formationRepository.GetAllAsync();
            
            // Calculate statistics
            var apprenants = await _utilisateurRepository.GetByRoleAsync("Apprenant");
            var inscriptions = await _inscriptionRepository.GetAllAsync();
            var validatedInscriptions = inscriptions.Where(i => i.Statut == "Validée").ToList();

            ViewBag.NbFormations = formations.Count();
            ViewBag.NbApprenants = apprenants.Count();
            ViewBag.NbInscriptions = validatedInscriptions.Count();
            ViewBag.TopFormations = formations.OrderByDescending(f => f.NbApprenants).Take(3).ToList();

            return View(formations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Admin Index");
            ViewBag.Error = "Erreur lors du chargement du dashboard";
            return View(new List<Formation>());
        }
    }

    // UTILISATEURS
    public async Task<IActionResult> Utilisateurs()
    {
        try
        {
            var utilisateurs = await _utilisateurRepository.GetAllAsync();
            // Filtrer pour ne pas afficher les admins si souhaité, ou afficher tout
            return View(utilisateurs.Where(u => u.Role != "Admin").ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting utilisateurs");
            ViewBag.Error = "Erreur lors du chargement des utilisateurs";
            return View(new List<Utilisateur>());
        }
    }

    public IActionResult CreateUtilisateur()
    {
        return View(new Utilisateur { Role = "Formateur" }); // Par défaut Formateur
    }

    [HttpPost]
    public async Task<IActionResult> CreateUtilisateur(Utilisateur utilisateur)
    {
        try
        {
            // Valider manuellement le rôle
            if (utilisateur.Role != "Formateur" && utilisateur.Role != "Apprenant")
            {
                ModelState.AddModelError("Role", "Le rôle doit être Formateur ou Apprenant");
            }

            if (!ModelState.IsValid)
            {
                return View(utilisateur);
            }

            // Vérifier si l'email existe déjà
            var exist = await _utilisateurRepository.GetByEmailAsync(utilisateur.Email);
            if (exist != null)
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                return View(utilisateur);
            }

            // Hacher le mot de passe
            utilisateur.PasswordHash = PasswordHelper.HashPassword(utilisateur.PasswordHash);
            utilisateur.Actif = true;
            utilisateur.DateCreation = DateTime.Now;

            var id = await _utilisateurRepository.CreateAsync(utilisateur);
            if (id > 0)
            {
                TempData["Success"] = "Utilisateur créé avec succès";
                return RedirectToAction("Utilisateurs");
            }

            ModelState.AddModelError("", "Erreur lors de la création de l'utilisateur");
            return View(utilisateur);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating utilisateur");
            ModelState.AddModelError("", "Erreur serveur");
            return View(utilisateur);
        }
    }

    // FORMATIONS
    public async Task<IActionResult> Formations()
    {
        try
        {
            var formations = await _formationRepository.GetAllAsync();
            return View(formations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting formations");
            ViewBag.Error = "Erreur lors du chargement des formations";
            return View(new List<Formation>());
        }
    }

    public async Task<IActionResult> CreateFormation()
    {
        return View(new Formation());
    }

    [HttpPost]
    public async Task<IActionResult> CreateFormation(Formation formation)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(formation);
            }

            var id = await _formationRepository.CreateAsync(formation);
            if (id > 0)
            {
                TempData["Success"] = "Formation créée avec succès";
                return RedirectToAction("Formations");
            }

            ModelState.AddModelError("", "Erreur lors de la création");
            return View(formation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating formation");
            ModelState.AddModelError("", "Erreur serveur");
            return View(formation);
        }
    }

    public async Task<IActionResult> EditFormation(int id)
    {
        try
        {
            var formation = await _formationRepository.GetByIdAsync(id);
            if (formation == null)
                return NotFound();

            return View(formation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting formation");
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> EditFormation(Formation formation)
    {
        try
        {
            if (!ModelState.IsValid)
                return View(formation);

            var success = await _formationRepository.UpdateAsync(formation);
            if (success)
            {
                TempData["Success"] = "Formation mise à jour avec succès";
                return RedirectToAction("Formations");
            }

            ModelState.AddModelError("", "Erreur lors de la mise à jour");
            return View(formation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating formation");
            ModelState.AddModelError("", "Erreur serveur");
            return View(formation);
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteFormation(int id)
    {
        try
        {
            var success = await _formationRepository.DeleteAsync(id);
            if (success)
            {
                TempData["Success"] = "Formation supprimée avec succès";
            }
            else
            {
                TempData["Error"] = "Erreur lors de la suppression";
            }

            return RedirectToAction("Formations");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting formation");
            TempData["Error"] = "Erreur serveur";
            return RedirectToAction("Formations");
        }
    }

    // MODULES
    public async Task<IActionResult> Modules(int? formationId)
    {
        try
        {
            IEnumerable<Module> modules;
            if (formationId.HasValue)
            {
                modules = await _moduleRepository.GetByFormationAsync(formationId.Value);
                ViewBag.FormationId = formationId;
            }
            else
            {
                modules = await _moduleRepository.GetAllAsync();
            }

            return View(modules);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting modules");
            ViewBag.Error = "Erreur lors du chargement des modules";
            return View(new List<Module>());
        }
    }

    public async Task<IActionResult> CreateModule()
    {
        try
        {
            var formations = await _formationRepository.GetAllAsync();
            var formateurs = await _utilisateurRepository.GetByRoleAsync("Formateur");
            ViewBag.Formations = formations;
            ViewBag.Formateurs = formateurs;
            return View(new Module());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error preparing create module");
            ViewBag.Error = "Erreur lors du chargement des données";
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateModule(Module module)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var formations = await _formationRepository.GetAllAsync();
                var formateurs = await _utilisateurRepository.GetByRoleAsync("Formateur");
                ViewBag.Formations = formations;
                ViewBag.Formateurs = formateurs;
                return View(module);
            }

            var id = await _moduleRepository.CreateAsync(module);
            if (id > 0)
            {
                TempData["Success"] = "Module créé avec succès";
                return RedirectToAction("Modules");
            }

            ModelState.AddModelError("", "Erreur lors de la création");
            return View(module);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating module");
            ModelState.AddModelError("", "Erreur serveur");
            return View(module);
        }
    }

    // SEANCES
    public async Task<IActionResult> Seances(int? moduleId)
    {
        try
        {
            IEnumerable<Seance> seances;
            if (moduleId.HasValue)
            {
                seances = await _seanceRepository.GetByModuleAsync(moduleId.Value);
                ViewBag.ModuleId = moduleId;
            }
            else
            {
                seances = await _seanceRepository.GetAllAsync();
            }

            return View(seances);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seances");
            ViewBag.Error = "Erreur lors du chargement des séances";
            return View(new List<Seance>());
        }
    }

    public async Task<IActionResult> CreateSeance()
    {
        try
        {
            var modules = await _moduleRepository.GetAllAsync();
            ViewBag.Modules = modules;
            return View(new Seance());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error preparing create seance");
            ViewBag.Error = "Erreur";
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateSeance(Seance seance)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var modules = await _moduleRepository.GetAllAsync();
                ViewBag.Modules = modules;
                return View(seance);
            }

            var id = await _seanceRepository.CreateAsync(seance);
            if (id > 0)
            {
                TempData["Success"] = "Séance créée avec succès";
                return RedirectToAction("Seances");
            }

            ModelState.AddModelError("", "Erreur lors de la création");
            return View(seance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating seance");
            ModelState.AddModelError("", "Erreur serveur");
            return View(seance);
        }
    }

    // INSCRIPTIONS
    public async Task<IActionResult> Inscriptions(string statut = "En attente")
    {
        try
        {
            var inscriptions = await _inscriptionRepository.GetByStatutAsync(statut);
            ViewBag.CurrentStatut = statut;
            return View(inscriptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting inscriptions");
            ViewBag.Error = "Erreur lors du chargement des inscriptions";
            return View(new List<Inscription>());
        }
    }

    [HttpPost]
    public async Task<IActionResult> ValidateInscription(int id)
    {
        try
        {
            var inscription = await _inscriptionRepository.GetByIdAsync(id);
            if (inscription == null)
                return NotFound();

            inscription.Statut = "Validée";
            var success = await _inscriptionRepository.UpdateAsync(inscription);
            if (success)
                TempData["Success"] = "Inscription validée";

            return RedirectToAction("Inscriptions");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating inscription");
            TempData["Error"] = "Erreur serveur";
            return RedirectToAction("Inscriptions");
        }
    }

    [HttpPost]
    public async Task<IActionResult> RejectInscription(int id)
    {
        try
        {
            var inscription = await _inscriptionRepository.GetByIdAsync(id);
            if (inscription == null)
                return NotFound();

            inscription.Statut = "Rejetée";
            var success = await _inscriptionRepository.UpdateAsync(inscription);
            if (success)
                TempData["Success"] = "Inscription rejetée";

            return RedirectToAction("Inscriptions");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting inscription");
            TempData["Error"] = "Erreur serveur";
            return RedirectToAction("Inscriptions");
        }
    }

    // EXAMENS
    public async Task<IActionResult> Examens(int? moduleId)
    {
        try
        {
            IEnumerable<Examen> examens;
            if (moduleId.HasValue)
            {
                examens = await _examenRepository.GetByModuleAsync(moduleId.Value);
                ViewBag.ModuleId = moduleId;
            }
            else
            {
                examens = await _examenRepository.GetAllAsync();
            }
            return View(examens);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting examens");
            ViewBag.Error = "Erreur lors du chargement des examens";
            return View(new List<Examen>());
        }
    }

    public async Task<IActionResult> CreateExamen()
    {
        try
        {
            var modules = await _moduleRepository.GetAllAsync();
            ViewBag.Modules = modules;
            return View(new Examen { Date = DateTime.Today.AddDays(7), Duree = 60 });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error preparing create examen");
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateExamen(Examen examen)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var modules = await _moduleRepository.GetAllAsync();
                ViewBag.Modules = modules;
                return View(examen);
            }

            var id = await _examenRepository.CreateAsync(examen);
            if (id > 0)
            {
                TempData["Success"] = "Examen créé avec succès";
                return RedirectToAction("Examens");
            }

            ModelState.AddModelError("", "Erreur lors de la création");
            return View(examen);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating examen");
            ModelState.AddModelError("", "Erreur serveur");
            return View(examen);
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteExamen(int id)
    {
        try
        {
            var success = await _examenRepository.DeleteAsync(id);
            TempData[success ? "Success" : "Error"] = success ? "Examen supprimé" : "Erreur lors de la suppression";
            return RedirectToAction("Examens");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting examen");
            TempData["Error"] = "Erreur serveur";
            return RedirectToAction("Examens");
        }
    }
}
