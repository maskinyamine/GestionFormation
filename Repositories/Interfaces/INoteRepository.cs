using GestionFormation.Models;

namespace GestionFormation.Repositories.Interfaces;

public interface INoteRepository
{
    Task<Note> GetByIdAsync(int id);
    Task<IEnumerable<Note>> GetByExamenAsync(int examenId);
    Task<IEnumerable<Note>> GetByApprenantAsync(int apprenantId);
    Task<decimal> GetMoyenneByApprenantAsync(int apprenantId);
    Task<decimal> GetMoyenneByModuleAsync(int moduleId, int apprenantId);
    Task<int> CreateAsync(Note note);
    Task<bool> UpdateAsync(Note note);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExisteAsync(int id);
    Task<IEnumerable<Note>> GetNotesByFormationAsync(int formationId);
}
