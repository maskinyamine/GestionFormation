using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlModuleRepository : IModuleRepository
{
    private readonly string _connStr;

    public SqlModuleRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Module> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT m.*, f.Titre AS NomFormation, u.Nom AS NomFormateur, u.Prenom AS PrenomFormateur
            FROM Module m
            JOIN Formation f ON m.FormationId = f.Id
            JOIN Utilisateur u ON m.FormateurId = u.Id
            WHERE m.Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapModule(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Module>> GetAllAsync()
    {
        const string sql = @"
            SELECT m.*, f.Titre AS NomFormation, u.Nom AS NomFormateur, u.Prenom AS PrenomFormateur
            FROM Module m
            JOIN Formation f ON m.FormationId = f.Id
            JOIN Utilisateur u ON m.FormateurId = u.Id
            ORDER BY f.Titre, m.Nom";

        var list = new List<Module>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapModule(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Module>> GetByFormationAsync(int formationId)
    {
        const string sql = @"
            SELECT m.*, f.Titre AS NomFormation, u.Nom AS NomFormateur, u.Prenom AS PrenomFormateur
            FROM Module m
            JOIN Formation f ON m.FormationId = f.Id
            JOIN Utilisateur u ON m.FormateurId = u.Id
            WHERE m.FormationId = @formationId
            ORDER BY m.Nom";

        var list = new List<Module>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formationId", formationId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapModule(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Module>> GetByFormateurAsync(int formateurId)
    {
        const string sql = @"
            SELECT m.*, f.Titre AS NomFormation, u.Nom AS NomFormateur, u.Prenom AS PrenomFormateur
            FROM Module m
            JOIN Formation f ON m.FormationId = f.Id
            JOIN Utilisateur u ON m.FormateurId = u.Id
            WHERE m.FormateurId = @formateurId
            ORDER BY f.Titre, m.Nom";

        var list = new List<Module>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formateurId", formateurId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapModule(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Module module)
    {
        const string sql = @"
            INSERT INTO Module (Nom, FormationId, FormateurId, Description, DateCreation)
            VALUES (@nom, @formationId, @formateurId, @description, @dateCreation);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@nom", module.Nom);
        cmd.Parameters.AddWithValue("@formationId", module.FormationId);
        cmd.Parameters.AddWithValue("@formateurId", module.FormateurId);
        cmd.Parameters.AddWithValue("@description", module.Description ?? "");
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Module module)
    {
        const string sql = @"
            UPDATE Module
            SET Nom = @nom, FormationId = @formationId, FormateurId = @formateurId, Description = @description
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", module.Id);
        cmd.Parameters.AddWithValue("@nom", module.Nom);
        cmd.Parameters.AddWithValue("@formationId", module.FormationId);
        cmd.Parameters.AddWithValue("@formateurId", module.FormateurId);
        cmd.Parameters.AddWithValue("@description", module.Description ?? "");

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Module WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Module WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    private static Module MapModule(DbDataReader reader)
    {
        return new Module
        {
            Id = Convert.ToInt32(reader["Id"]),
            Nom = reader["Nom"].ToString(),
            FormationId = Convert.ToInt32(reader["FormationId"]),
            FormateurId = Convert.ToInt32(reader["FormateurId"]),
            Description = reader["Description"]?.ToString(),
            DateCreation = (DateTime)reader["DateCreation"],
            NomFormation = reader["NomFormation"].ToString(),
            NomFormateur = reader["NomFormateur"].ToString(),
            PrenomFormateur = reader["PrenomFormateur"].ToString()
        };
    }
}
