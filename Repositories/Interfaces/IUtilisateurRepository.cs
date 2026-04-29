using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface IUtilisateurRepository
{
    Task<Utilisateur> GetByIdAsync(int id);
    Task<Utilisateur> GetByEmailAsync(string email);
    Task<IEnumerable<Utilisateur>> GetAllAsync();
    Task<IEnumerable<Utilisateur>> GetByRoleAsync(string role);
    Task<int> CreateAsync(Utilisateur utilisateur);
    Task<bool> UpdateAsync(Utilisateur utilisateur);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
}
