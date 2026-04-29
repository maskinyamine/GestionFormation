using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFormation.Models;

public class Module
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du module est obligatoire")]
    [StringLength(200, MinimumLength = 3)]
    public string Nom { get; set; }

    [Required(ErrorMessage = "La formation est obligatoire")]
    public int FormationId { get; set; }

    [Required(ErrorMessage = "Le formateur est obligatoire")]
    public int FormateurId { get; set; }

    [StringLength(int.MaxValue)]
    public string Description { get; set; }

    public DateTime DateCreation { get; set; }

    // Navigation properties
    public string NomFormation { get; set; }
    public string NomFormateur { get; set; }
    public string PrenomFormateur { get; set; }
    public List<Seance> Seances { get; set; } = new();
    public List<Examen> Examens { get; set; } = new();

    [NotMapped]
    public string NomCompletFormateur => $"{PrenomFormateur} {NomFormateur}";
}
