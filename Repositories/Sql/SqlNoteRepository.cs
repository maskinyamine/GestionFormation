using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlNoteRepository : INoteRepository
{
    private readonly string _connStr;

    public SqlNoteRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Note> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT n.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   e.Titre AS NomExamen, m.Nom AS NomModule
            FROM Note n
            JOIN Examen e ON n.ExamenId = e.Id
            JOIN Module m ON e.ModuleId = m.Id
            JOIN Utilisateur app ON n.ApprenantId = app.Id
            WHERE n.Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapNote(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Note>> GetAllAsync()
    {
        const string sql = @"
            SELECT n.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   e.Titre AS NomExamen, m.Nom AS NomModule
            FROM Note n
            JOIN Examen e ON n.ExamenId = e.Id
            JOIN Module m ON e.ModuleId = m.Id
            JOIN Utilisateur app ON n.ApprenantId = app.Id
            ORDER BY e.Date DESC";

        var list = new List<Note>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapNote(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Note>> GetByExamenAsync(int examenId)
    {
        const string sql = @"
            SELECT n.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   e.Titre AS NomExamen, m.Nom AS NomModule
            FROM Note n
            JOIN Examen e ON n.ExamenId = e.Id
            JOIN Module m ON e.ModuleId = m.Id
            JOIN Utilisateur app ON n.ApprenantId = app.Id
            WHERE n.ExamenId = @examenId
            ORDER BY app.Nom";

        var list = new List<Note>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@examenId", examenId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapNote(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Note>> GetByApprenantAsync(int apprenantId)
    {
        const string sql = @"
            SELECT n.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   e.Titre AS NomExamen, m.Nom AS NomModule
            FROM Note n
            JOIN Examen e ON n.ExamenId = e.Id
            JOIN Module m ON e.ModuleId = m.Id
            JOIN Utilisateur app ON n.ApprenantId = app.Id
            WHERE n.ApprenantId = @apprenantId
            ORDER BY e.Date DESC";

        var list = new List<Note>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapNote(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Note note)
    {
        const string sql = @"
            INSERT INTO Note (ExamenId, ApprenantId, Valeur, Commentaire, DateCreation)
            VALUES (@examenId, @apprenantId, @valeur, @commentaire, @dateCreation);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@examenId", note.ExamenId);
        cmd.Parameters.AddWithValue("@apprenantId", note.ApprenantId);
        cmd.Parameters.AddWithValue("@valeur", note.Valeur);
        cmd.Parameters.AddWithValue("@commentaire", note.Commentaire ?? "");
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Note note)
    {
        const string sql = @"
            UPDATE Note
            SET ExamenId = @examenId, ApprenantId = @apprenantId, Valeur = @valeur, Commentaire = @commentaire
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", note.Id);
        cmd.Parameters.AddWithValue("@examenId", note.ExamenId);
        cmd.Parameters.AddWithValue("@apprenantId", note.ApprenantId);
        cmd.Parameters.AddWithValue("@valeur", note.Valeur);
        cmd.Parameters.AddWithValue("@commentaire", note.Commentaire ?? "");

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Note WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Note WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    public async Task<decimal> GetMoyenneByModuleAsync(int apprenantId, int moduleId)
    {
        const string sql = @"
            SELECT AVG(n.Valeur) 
            FROM Note n
            JOIN Examen e ON n.ExamenId = e.Id
            WHERE n.ApprenantId = @apprenantId AND e.ModuleId = @moduleId";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);
        cmd.Parameters.AddWithValue("@moduleId", moduleId);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != DBNull.Value ? (decimal)result : 0;
    }

    public async Task<decimal> GetMoyenneByApprenantAsync(int apprenantId)
    {
        const string sql = @"
            SELECT AVG(n.Valeur)
            FROM Note n
            WHERE n.ApprenantId = @apprenantId";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != DBNull.Value ? (decimal)result : 0;
    }

    public async Task<IEnumerable<Note>> GetNotesByFormationAsync(int formationId)
    {
        const string sql = @"
            SELECT n.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   e.Titre AS NomExamen, m.Nom AS NomModule
            FROM Note n
            JOIN Examen e ON n.ExamenId = e.Id
            JOIN Module m ON e.ModuleId = m.Id
            JOIN Utilisateur app ON n.ApprenantId = app.Id
            WHERE m.FormationId = @formationId
            ORDER BY e.Date DESC";

        var list = new List<Note>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formationId", formationId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapNote(reader));
        }
        return list;
    }

    private static Note MapNote(DbDataReader reader)
    {
        return new Note
        {
            Id = Convert.ToInt32(reader["Id"]),
            ExamenId = Convert.ToInt32(reader["ExamenId"]),
            ApprenantId = Convert.ToInt32(reader["ApprenantId"]),
            Valeur = (decimal)reader["Valeur"],
            Commentaire = reader["Commentaire"]?.ToString(),
            DateCreation = (DateTime)reader["DateCreation"],
            NomApprenant = reader["NomApprenant"].ToString(),
            PrenomApprenant = reader["PrenomApprenant"].ToString(),
            NomExamen = reader["NomExamen"].ToString(),
            NomModule = reader["NomModule"].ToString()
        };
    }
}
