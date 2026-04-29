using System.ComponentModel.DataAnnotations;

namespace GestionFormation.Models;

public class Inscription
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "La formation est obligatoire")]
    public int FormationId { get; set; }

    [Required(ErrorMessage = "L'apprenant est obligatoire")]
    public int ApprenantId { get; set; }

    public DateTime DateInscription { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le statut est obligatoire")]
    [StringLength(20)]
    public string Statut { get; set; } = "En attente"; // En attente, Validée, Rejetée, Annulée

    // Navigation properties
    public string NomFormation { get; set; }
    public string NomApprenant { get; set; }
    public string PrenomApprenant { get; set; }
    public string EmailApprenant { get; set; }

    public string NomCompletApprenant => $"{PrenomApprenant} {NomApprenant}";

    public string StatutBadge => Statut switch
    {
        "Validée" => "success",
        "En attente" => "warning",
        "Rejetée" => "danger",
        "Annulée" => "secondary",
        _ => "secondary"
    };
}
