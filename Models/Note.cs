using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFormation.Models;

public class Note
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "L'examen est obligatoire")]
    public int ExamenId { get; set; }

    [Required(ErrorMessage = "L'apprenant est obligatoire")]
    public int ApprenantId { get; set; }

    [Required(ErrorMessage = "La note est obligatoire")]
    [Range(0, 20, ErrorMessage = "La note doit être entre 0 et 20")]
    public decimal Valeur { get; set; }

    [StringLength(500)]
    public string Commentaire { get; set; }

    public DateTime DateCreation { get; set; }

    // Navigation properties
    public string NomApprenant { get; set; }
    public string PrenomApprenant { get; set; }
    public string NomExamen { get; set; }
    public string NomModule { get; set; }
    public string TypeExamen { get; set; }
    public DateTime? DateExamen { get; set; }

    [NotMapped]
    public string NomCompletApprenant => $"{PrenomApprenant} {NomApprenant}";

    [NotMapped]
    public string ResultatBadge => Valeur switch
    {
        >= 16 => "success",
        >= 14 => "info",
        >= 12 => "warning",
        >= 10 => "secondary",
        _ => "danger"
    };

    [NotMapped]
    public bool Reussi => Valeur >= 10;
}
