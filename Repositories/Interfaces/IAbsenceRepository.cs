using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface IAbsenceRepository
{
    Task<Absence> GetByIdAsync(int id);
    Task<IEnumerable<Absence>> GetBySeanceAsync(int seanceId);
    Task<IEnumerable<Absence>> GetByApprenantAsync(int apprenantId);
    Task<int> GetNbAbsencesNonJustifieesAsync(int apprenantId);
    Task<int> GetNbAbsencesJustifieesAsync(int apprenantId);
    Task<int> CreateAsync(Absence absence);
    Task<bool> UpdateAsync(Absence absence);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
    Task<IEnumerable<Absence>> GetAbsencesByFormationAsync(int formationId);
}
