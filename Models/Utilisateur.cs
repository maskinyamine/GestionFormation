using System.ComponentModel.DataAnnotations;

namespace GestionFormation.Models;

public class Utilisateur
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(100, MinimumLength = 2)]
    public string Nom { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    [StringLength(100, MinimumLength = 2)]
    public string Prenom { get; set; }

    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Format email invalide")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    [StringLength(255, MinimumLength = 6)]
    public string PasswordHash { get; set; }

    [Required(ErrorMessage = "Le rôle est obligatoire")]
    public string Role { get; set; } // Admin, Formateur, Apprenant

    public DateTime DateCreation { get; set; }

    public bool Actif { get; set; } = true;

    // For display
    public string NomComplet => $"{Prenom} {Nom}";
}
