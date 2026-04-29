using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface IExamenRepository
{
    Task<Examen> GetByIdAsync(int id);
    Task<IEnumerable<Examen>> GetAllAsync();
    Task<IEnumerable<Examen>> GetByModuleAsync(int moduleId);
    Task<IEnumerable<Examen>> GetByFormationAsync(int formationId);
    Task<int> CreateAsync(Examen examen);
    Task<bool> UpdateAsync(Examen examen);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
}
