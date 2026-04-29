using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFormation.Models;

public class Examen
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le module est obligatoire")]
    public int ModuleId { get; set; }

    [Required(ErrorMessage = "La date est obligatoire")]
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Le type est obligatoire")]
    [StringLength(20)]
    public string Type { get; set; } // QCM, TP, Oral

    [Required(ErrorMessage = "Le titre est obligatoire")]
    [StringLength(200, MinimumLength = 3)]
    public string Titre { get; set; }

    [Range(15, 300, ErrorMessage = "La durée doit être entre 15 et 300 minutes")]
    public int Duree { get; set; } = 120; // in minutes

    public DateTime DateCreation { get; set; }

    // Navigation properties
    public string NomModule { get; set; }
    public List<Note> Notes { get; set; } = new();

    [NotMapped]
    public string DateAffichage => Date.ToString("dd/MM/yyyy HH:mm");

    [NotMapped]
    public string TypeBadge => Type switch
    {
        "QCM" => "primary",
        "TP" => "info",
        "Oral" => "warning",
        _ => "secondary"
    };
}
