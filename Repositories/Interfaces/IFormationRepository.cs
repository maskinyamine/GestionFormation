using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface IFormationRepository
{
    Task<Formation> GetByIdAsync(int id);
    Task<IEnumerable<Formation>> GetAllAsync();
    Task<IEnumerable<Formation>> GetByStatusAsync(string status);
    Task<IEnumerable<Formation>> GetFormationsByApprenantAsync(int apprenantId);
    Task<int> CreateAsync(Formation formation);
    Task<bool> UpdateAsync(Formation formation);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
    Task<IEnumerable<Module>> GetModulesByFormationAsync(int formationId);
}
