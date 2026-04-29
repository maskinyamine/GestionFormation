using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface ISeanceRepository
{
    Task<Seance> GetByIdAsync(int id);
    Task<IEnumerable<Seance>> GetAllAsync();
    Task<IEnumerable<Seance>> GetByModuleAsync(int moduleId);
    Task<IEnumerable<Seance>> GetByApprenantAsync(int apprenantId);
    Task<IEnumerable<Seance>> GetByFormateurAsync(int formateurId);
    Task<IEnumerable<Seance>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
    Task<int> CreateAsync(Seance seance);
    Task<bool> UpdateAsync(Seance seance);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
}
