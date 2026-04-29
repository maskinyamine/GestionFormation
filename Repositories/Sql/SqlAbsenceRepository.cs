using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlAbsenceRepository : IAbsenceRepository
{
    private readonly string _connStr;

    public SqlAbsenceRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Absence> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT a.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   s.Date AS DateSeance, s.HeureDebut AS HeureDebutSeance, s.Titre AS TitreSeance,
                   m.Nom AS NomModule
            FROM Absence a
            JOIN Seance s ON a.SeanceId = s.Id
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Utilisateur app ON a.ApprenantId = app.Id
            WHERE a.Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapAbsence(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Absence>> GetAllAsync()
    {
        const string sql = @"
            SELECT a.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   s.Date AS DateSeance, s.HeureDebut AS HeureDebutSeance, s.Titre AS TitreSeance,
                   m.Nom AS NomModule
            FROM Absence a
            JOIN Seance s ON a.SeanceId = s.Id
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Utilisateur app ON a.ApprenantId = app.Id
            ORDER BY s.Date DESC";

        var list = new List<Absence>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapAbsence(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Absence>> GetBySeanceAsync(int seanceId)
    {
        const string sql = @"
            SELECT a.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   s.Date AS DateSeance, s.HeureDebut AS HeureDebutSeance, s.Titre AS TitreSeance,
                   m.Nom AS NomModule
            FROM Absence a
            JOIN Seance s ON a.SeanceId = s.Id
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Utilisateur app ON a.ApprenantId = app.Id
            WHERE a.SeanceId = @seanceId
            ORDER BY app.Nom";

        var list = new List<Absence>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@seanceId", seanceId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapAbsence(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Absence>> GetByApprenantAsync(int apprenantId)
    {
        const string sql = @"
            SELECT a.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   s.Date AS DateSeance, s.HeureDebut AS HeureDebutSeance, s.Titre AS TitreSeance,
                   m.Nom AS NomModule
            FROM Absence a
            JOIN Seance s ON a.SeanceId = s.Id
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Utilisateur app ON a.ApprenantId = app.Id
            WHERE a.ApprenantId = @apprenantId
            ORDER BY s.Date DESC";

        var list = new List<Absence>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapAbsence(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Absence absence)
    {
        const string sql = @"
            INSERT INTO Absence (SeanceId, ApprenantId, Justifiee, Motif, DateCreation)
            VALUES (@seanceId, @apprenantId, @justifiee, @motif, @dateCreation);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@seanceId", absence.SeanceId);
        cmd.Parameters.AddWithValue("@apprenantId", absence.ApprenantId);
        cmd.Parameters.AddWithValue("@justifiee", absence.Justifiee);
        cmd.Parameters.AddWithValue("@motif", absence.Motif ?? "");
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Absence absence)
    {
        const string sql = @"
            UPDATE Absence
            SET SeanceId = @seanceId, ApprenantId = @apprenantId, Justifiee = @justifiee, Motif = @motif
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", absence.Id);
        cmd.Parameters.AddWithValue("@seanceId", absence.SeanceId);
        cmd.Parameters.AddWithValue("@apprenantId", absence.ApprenantId);
        cmd.Parameters.AddWithValue("@justifiee", absence.Justifiee);
        cmd.Parameters.AddWithValue("@motif", absence.Motif ?? "");

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Absence WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Absence WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    public async Task<int> GetNbAbsencesNonJustifieesAsync(int apprenantId)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM Absence
            WHERE ApprenantId = @apprenantId AND Justifiee = 0";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count;
    }

    public async Task<int> GetNbAbsencesJustifieesAsync(int apprenantId)
    {
        const string sql = @"
            SELECT COUNT(*)
            FROM Absence
            WHERE ApprenantId = @apprenantId AND Justifiee = 1";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count;
    }

    public async Task<IEnumerable<Absence>> GetAbsencesByFormationAsync(int formationId)
    {
        const string sql = @"
            SELECT a.*, 
                   app.Nom AS NomApprenant, app.Prenom AS PrenomApprenant,
                   s.Date AS DateSeance, s.HeureDebut AS HeureDebutSeance, s.Titre AS TitreSeance,
                   m.Nom AS NomModule
            FROM Absence a
            JOIN Seance s ON a.SeanceId = s.Id
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Utilisateur app ON a.ApprenantId = app.Id
            WHERE m.FormationId = @formationId
            ORDER BY s.Date DESC";

        var list = new List<Absence>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formationId", formationId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapAbsence(reader));
        }
        return list;
    }

    private static Absence MapAbsence(DbDataReader reader)
    {
        return new Absence
        {
            Id = Convert.ToInt32(reader["Id"]),
            SeanceId = Convert.ToInt32(reader["SeanceId"]),
            ApprenantId = Convert.ToInt32(reader["ApprenantId"]),
            Justifiee = Convert.ToBoolean(reader["Justifiee"]),
            Motif = reader["Motif"]?.ToString(),
            DateCreation = (DateTime)reader["DateCreation"],
            NomApprenant = reader["NomApprenant"].ToString(),
            PrenomApprenant = reader["PrenomApprenant"].ToString(),
            DateSeance = (DateTime)reader["DateSeance"],
            HeureDebutSeance = (TimeSpan)reader["HeureDebutSeance"],
            TitreSeance = reader["TitreSeance"]?.ToString(),
            NomModule = reader["NomModule"].ToString()
        };
    }
}
