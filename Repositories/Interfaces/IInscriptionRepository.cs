using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface IInscriptionRepository
{
    Task<Inscription> GetByIdAsync(int id);
    Task<IEnumerable<Inscription>> GetAllAsync();
    Task<IEnumerable<Inscription>> GetByFormationAsync(int formationId);
    Task<IEnumerable<Inscription>> GetByApprenantAsync(int apprenantId);
    Task<IEnumerable<Inscription>> GetByStatutAsync(string statut);
    Task<int> CreateAsync(Inscription inscription);
    Task<bool> UpdateAsync(Inscription inscription);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
}
