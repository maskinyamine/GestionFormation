using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlSeanceRepository : ISeanceRepository
{
    private readonly string _connStr;

    public SqlSeanceRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Seance> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT s.*, m.Nom AS NomModule,
                   (SELECT COUNT(*) FROM Inscription i 
                    JOIN Utilisateur u ON i.ApprenantId = u.Id 
                    WHERE i.FormationId = m.FormationId AND i.Statut = 'Validée') AS NbApprenants,
                   (SELECT COUNT(*) FROM Absence WHERE SeanceId = s.Id) AS NbAbsences
            FROM Seance s
            JOIN Module m ON s.ModuleId = m.Id
            WHERE s.Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapSeance(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Seance>> GetAllAsync()
    {
        const string sql = @"
            SELECT s.*, m.Nom AS NomModule,
                   (SELECT COUNT(*) FROM Inscription i 
                    JOIN Utilisateur u ON i.ApprenantId = u.Id 
                    WHERE i.FormationId = m.FormationId AND i.Statut = 'Validée') AS NbApprenants,
                   (SELECT COUNT(*) FROM Absence WHERE SeanceId = s.Id) AS NbAbsences
            FROM Seance s
            JOIN Module m ON s.ModuleId = m.Id
            ORDER BY s.Date DESC, s.HeureDebut";

        var list = new List<Seance>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapSeance(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Seance>> GetByModuleAsync(int moduleId)
    {
        const string sql = @"
            SELECT s.*, m.Nom AS NomModule,
                   (SELECT COUNT(*) FROM Inscription i 
                    JOIN Utilisateur u ON i.ApprenantId = u.Id 
                    WHERE i.FormationId = m.FormationId AND i.Statut = 'Validée') AS NbApprenants,
                   (SELECT COUNT(*) FROM Absence WHERE SeanceId = s.Id) AS NbAbsences
            FROM Seance s
            JOIN Module m ON s.ModuleId = m.Id
            WHERE s.ModuleId = @moduleId
            ORDER BY s.Date DESC, s.HeureDebut";

        var list = new List<Seance>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@moduleId", moduleId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapSeance(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Seance>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
    {
        const string sql = @"
            SELECT s.*, m.Nom AS NomModule,
                   (SELECT COUNT(*) FROM Inscription i 
                    JOIN Utilisateur u ON i.ApprenantId = u.Id 
                    WHERE i.FormationId = m.FormationId AND i.Statut = 'Validée') AS NbApprenants,
                   (SELECT COUNT(*) FROM Absence WHERE SeanceId = s.Id) AS NbAbsences
            FROM Seance s
            JOIN Module m ON s.ModuleId = m.Id
            WHERE s.Date >= @dateDebut AND s.Date <= @dateFin
            ORDER BY s.Date, s.HeureDebut";

        var list = new List<Seance>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@dateDebut", dateDebut);
        cmd.Parameters.AddWithValue("@dateFin", dateFin);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapSeance(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Seance seance)
    {
        const string sql = @"
            INSERT INTO Seance (ModuleId, Date, HeureDebut, HeureFin, Salle, Titre, Description, DateCreation)
            VALUES (@moduleId, @date, @heureDebut, @heureFin, @salle, @titre, @description, @dateCreation);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@moduleId", seance.ModuleId);
        cmd.Parameters.AddWithValue("@date", seance.Date);
        cmd.Parameters.AddWithValue("@heureDebut", seance.HeureDebut);
        cmd.Parameters.AddWithValue("@heureFin", seance.HeureFin);
        cmd.Parameters.AddWithValue("@salle", seance.Salle ?? "");
        cmd.Parameters.AddWithValue("@titre", seance.Titre ?? "");
        cmd.Parameters.AddWithValue("@description", seance.Description ?? "");
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Seance seance)
    {
        const string sql = @"
            UPDATE Seance
            SET ModuleId = @moduleId, Date = @date, HeureDebut = @heureDebut, 
                HeureFin = @heureFin, Salle = @salle, Titre = @titre, Description = @description
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", seance.Id);
        cmd.Parameters.AddWithValue("@moduleId", seance.ModuleId);
        cmd.Parameters.AddWithValue("@date", seance.Date);
        cmd.Parameters.AddWithValue("@heureDebut", seance.HeureDebut);
        cmd.Parameters.AddWithValue("@heureFin", seance.HeureFin);
        cmd.Parameters.AddWithValue("@salle", seance.Salle ?? "");
        cmd.Parameters.AddWithValue("@titre", seance.Titre ?? "");
        cmd.Parameters.AddWithValue("@description", seance.Description ?? "");

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Seance WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Seance WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    public async Task<IEnumerable<Seance>> GetByApprenantAsync(int apprenantId)
    {
        const string sql = @"
            SELECT DISTINCT s.*, m.Nom AS NomModule,
                   (SELECT COUNT(*) FROM Inscription i 
                    JOIN Utilisateur u ON i.ApprenantId = u.Id 
                    WHERE i.FormationId = m.FormationId AND i.Statut = 'Validée') AS NbApprenants,
                   (SELECT COUNT(*) FROM Absence WHERE SeanceId = s.Id) AS NbAbsences
            FROM Seance s
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Formation f ON m.FormationId = f.Id
            JOIN Inscription i ON f.Id = i.FormationId
            WHERE i.ApprenantId = @apprenantId AND i.Statut = 'Validée'
            ORDER BY s.Date DESC, s.HeureDebut";

        var list = new List<Seance>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapSeance(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Seance>> GetByFormateurAsync(int formateurId)
    {
        const string sql = @"
            SELECT s.*, m.Nom AS NomModule,
                   (SELECT COUNT(*) FROM Inscription i 
                    JOIN Utilisateur u ON i.ApprenantId = u.Id 
                    WHERE i.FormationId = m.FormationId AND i.Statut = 'Validée') AS NbApprenants,
                   (SELECT COUNT(*) FROM Absence WHERE SeanceId = s.Id) AS NbAbsences
            FROM Seance s
            JOIN Module m ON s.ModuleId = m.Id
            JOIN Formation f ON m.FormationId = f.Id
            WHERE f.FormateurId = @formateurId
            ORDER BY s.Date DESC, s.HeureDebut";

        var list = new List<Seance>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formateurId", formateurId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapSeance(reader));
        }
        return list;
    }

    private static Seance MapSeance(DbDataReader reader)
    {
        return new Seance
        {
            Id = Convert.ToInt32(reader["Id"]),
            ModuleId = Convert.ToInt32(reader["ModuleId"]),
            Date = (DateTime)reader["Date"],
            HeureDebut = (TimeSpan)reader["HeureDebut"],
            HeureFin = (TimeSpan)reader["HeureFin"],
            Salle = reader["Salle"]?.ToString(),
            Titre = reader["Titre"]?.ToString(),
            Description = reader["Description"]?.ToString(),
            DateCreation = (DateTime)reader["DateCreation"],
            NomModule = reader["NomModule"].ToString(),
            NbApprenants = Convert.ToInt32(reader["NbApprenants"]),
            NbAbsences = Convert.ToInt32(reader["NbAbsences"])
        };
    }
}
