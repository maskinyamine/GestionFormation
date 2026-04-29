using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFormation.Models;

public class Absence
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "La séance est obligatoire")]
    public int SeanceId { get; set; }

    [Required(ErrorMessage = "L'apprenant est obligatoire")]
    public int ApprenantId { get; set; }

    public bool Justifiee { get; set; } = false;

    [StringLength(500)]
    public string Motif { get; set; }

    public DateTime DateCreation { get; set; }

    // Navigation properties
    public string NomApprenant { get; set; }
    public string PrenomApprenant { get; set; }
    public DateTime DateSeance { get; set; }
    public TimeSpan HeureDebutSeance { get; set; }
    public string TitreSeance { get; set; }
    public string NomModule { get; set; }

    [NotMapped]
    public string NomCompletApprenant => $"{PrenomApprenant} {NomApprenant}";

    [NotMapped]
    public string JustificativeBadge => Justifiee ? "success" : "danger";

    [NotMapped]
    public string JustificatifText => Justifiee ? "Justifiée" : "Non justifiée";
}
