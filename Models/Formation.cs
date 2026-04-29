using System.ComponentModel.DataAnnotations;

namespace GestionFormation.Models;

public class Formation
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire")]
    [StringLength(200, MinimumLength = 5)]
    public string Titre { get; set; }

    [StringLength(int.MaxValue)]
    public string Description { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire")]
    [DataType(DataType.DateTime)]
    public DateTime DateDebut { get; set; }

    [Required(ErrorMessage = "La date de fin est obligatoire")]
    [DataType(DataType.DateTime)]
    public DateTime DateFin { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Planifiée"; // Planifiée, En cours, Terminée

    public DateTime DateCreation { get; set; }

    // Navigation properties (loaded manually via repositories)
    public List<Module> Modules { get; set; } = new();
    public List<Inscription> Inscriptions { get; set; } = new();

    public int NbApprenants { get; set; }
    public int NbModules { get; set; }
}
