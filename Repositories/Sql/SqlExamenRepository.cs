using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlExamenRepository : IExamenRepository
{
    private readonly string _connStr;

    public SqlExamenRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Examen> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT e.*, m.Nom AS NomModule
            FROM Examen e
            JOIN Module m ON e.ModuleId = m.Id
            WHERE e.Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapExamen(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Examen>> GetAllAsync()
    {
        const string sql = @"
            SELECT e.*, m.Nom AS NomModule
            FROM Examen e
            JOIN Module m ON e.ModuleId = m.Id
            ORDER BY e.Date DESC";

        var list = new List<Examen>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapExamen(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Examen>> GetByModuleAsync(int moduleId)
    {
        const string sql = @"
            SELECT e.*, m.Nom AS NomModule
            FROM Examen e
            JOIN Module m ON e.ModuleId = m.Id
            WHERE e.ModuleId = @moduleId
            ORDER BY e.Date DESC";

        var list = new List<Examen>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@moduleId", moduleId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapExamen(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Examen>> GetByTypeAsync(string type)
    {
        const string sql = @"
            SELECT e.*, m.Nom AS NomModule
            FROM Examen e
            JOIN Module m ON e.ModuleId = m.Id
            WHERE e.Type = @type
            ORDER BY e.Date DESC";

        var list = new List<Examen>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@type", type);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapExamen(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Examen examen)
    {
        const string sql = @"
            INSERT INTO Examen (ModuleId, Date, Type, Titre, Duree, DateCreation)
            VALUES (@moduleId, @date, @type, @titre, @duree, @dateCreation);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@moduleId", examen.ModuleId);
        cmd.Parameters.AddWithValue("@date", examen.Date);
        cmd.Parameters.AddWithValue("@type", examen.Type);
        cmd.Parameters.AddWithValue("@titre", examen.Titre ?? "");
        cmd.Parameters.AddWithValue("@duree", examen.Duree);
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Examen examen)
    {
        const string sql = @"
            UPDATE Examen
            SET ModuleId = @moduleId, Date = @date, Type = @type, Titre = @titre, Duree = @duree
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", examen.Id);
        cmd.Parameters.AddWithValue("@moduleId", examen.ModuleId);
        cmd.Parameters.AddWithValue("@date", examen.Date);
        cmd.Parameters.AddWithValue("@type", examen.Type);
        cmd.Parameters.AddWithValue("@titre", examen.Titre ?? "");
        cmd.Parameters.AddWithValue("@duree", examen.Duree);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Examen WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Examen WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    public async Task<IEnumerable<Examen>> GetByFormationAsync(int formationId)
    {
        const string sql = @"
            SELECT DISTINCT e.*, m.Nom AS NomModule
            FROM Examen e
            JOIN Module m ON e.ModuleId = m.Id
            WHERE m.FormationId = @formationId
            ORDER BY e.Date DESC";

        var list = new List<Examen>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formationId", formationId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapExamen(reader));
        }
        return list;
    }

    private static Examen MapExamen(DbDataReader reader)
    {
        return new Examen
        {
            Id = Convert.ToInt32(reader["Id"]),
            ModuleId = Convert.ToInt32(reader["ModuleId"]),
            Date = (DateTime)reader["Date"],
            Type = reader["Type"].ToString(),
            Titre = reader["Titre"]?.ToString(),
            Duree = Convert.ToInt32(reader["Duree"]),
            DateCreation = (DateTime)reader["DateCreation"],
            NomModule = reader["NomModule"].ToString()
        };
    }
}
