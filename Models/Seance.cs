using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFormation.Models;

public class Seance
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le module est obligatoire")]
    public int ModuleId { get; set; }

    [Required(ErrorMessage = "La date est obligatoire")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "L'heure de début est obligatoire")]
    [DataType(DataType.Time)]
    public TimeSpan HeureDebut { get; set; }

    [Required(ErrorMessage = "L'heure de fin est obligatoire")]
    [DataType(DataType.Time)]
    public TimeSpan HeureFin { get; set; }

    [StringLength(100)]
    public string Salle { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire")]
    [StringLength(200, MinimumLength = 3)]
    public string Titre { get; set; }

    [StringLength(int.MaxValue)]
    public string Description { get; set; }

    public DateTime DateCreation { get; set; }

    // Navigation properties (loaded manually via JOINs)
    public string NomModule { get; set; }
    public int? NbApprenants { get; set; }
    public int? NbAbsences { get; set; }

    [NotMapped]
    public DateTime DateHeure => Date.Add(HeureDebut);

    [NotMapped]
    public string Affichage => $"{Date:dd/MM/yyyy} de {HeureDebut:hh\\:mm} à {HeureFin:hh\\:mm} - Salle {Salle}";
}
