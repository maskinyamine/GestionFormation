using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface IModuleRepository
{
    Task<Module> GetByIdAsync(int id);
    Task<IEnumerable<Module>> GetAllAsync();
    Task<IEnumerable<Module>> GetByFormationAsync(int formationId);
    Task<IEnumerable<Module>> GetByFormateurAsync(int formateurId);
    Task<int> CreateAsync(Module module);
    Task<bool> UpdateAsync(Module module);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
}
