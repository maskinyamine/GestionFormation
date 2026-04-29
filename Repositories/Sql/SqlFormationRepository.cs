using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlFormationRepository : IFormationRepository
{
    private readonly string _connStr;

    public SqlFormationRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Formation> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Formation WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapFormation(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Formation>> GetAllAsync()
    {
        const string sql = @"
            SELECT f.*, 
                   COUNT(DISTINCT i.Id) AS NbApprenants,
                   COUNT(DISTINCT m.Id) AS NbModules
            FROM Formation f
            LEFT JOIN Inscription i ON f.Id = i.FormationId
            LEFT JOIN Module m ON f.Id = m.FormationId
            GROUP BY f.Id, f.Titre, f.Description, f.DateDebut, f.DateFin, f.Status, f.DateCreation
            ORDER BY f.DateDebut DESC";

        var list = new List<Formation>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapFormationWithCounts(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Formation>> GetByStatusAsync(string status)
    {
        const string sql = @"
            SELECT f.*, 
                   COUNT(DISTINCT i.Id) AS NbApprenants,
                   COUNT(DISTINCT m.Id) AS NbModules
            FROM Formation f
            LEFT JOIN Inscription i ON f.Id = i.FormationId
            LEFT JOIN Module m ON f.Id = m.FormationId
            WHERE f.Status = @status
            GROUP BY f.Id, f.Titre, f.Description, f.DateDebut, f.DateFin, f.Status, f.DateCreation
            ORDER BY f.DateDebut DESC";

        var list = new List<Formation>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@status", status);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapFormationWithCounts(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Formation>> GetFormationsByApprenantAsync(int apprenantId)
    {
        const string sql = @"
            SELECT DISTINCT f.* 
            FROM Formation f
            INNER JOIN Inscription i ON f.Id = i.FormationId
            WHERE i.ApprenantId = @apprenantId AND i.Statut = 'Validée'
            ORDER BY f.DateDebut DESC";

        var list = new List<Formation>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapFormation(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Formation formation)
    {
        const string sql = @"
            INSERT INTO Formation (Titre, Description, DateDebut, DateFin, Status, DateCreation)
            VALUES (@titre, @description, @dateDebut, @dateFin, @status, @dateCreation);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@titre", formation.Titre);
        cmd.Parameters.AddWithValue("@description", formation.Description ?? "");
        cmd.Parameters.AddWithValue("@dateDebut", formation.DateDebut);
        cmd.Parameters.AddWithValue("@dateFin", formation.DateFin);
        cmd.Parameters.AddWithValue("@status", formation.Status ?? "Planifiée");
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Formation formation)
    {
        const string sql = @"
            UPDATE Formation
            SET Titre = @titre, Description = @description, 
                DateDebut = @dateDebut, DateFin = @dateFin, Status = @status
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", formation.Id);
        cmd.Parameters.AddWithValue("@titre", formation.Titre);
        cmd.Parameters.AddWithValue("@description", formation.Description ?? "");
        cmd.Parameters.AddWithValue("@dateDebut", formation.DateDebut);
        cmd.Parameters.AddWithValue("@dateFin", formation.DateFin);
        cmd.Parameters.AddWithValue("@status", formation.Status ?? "Planifiée");

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Formation WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Formation WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    public async Task<IEnumerable<Module>> GetModulesByFormationAsync(int formationId)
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

    private static Formation MapFormation(DbDataReader reader)
    {
        return new Formation
        {
            Id = Convert.ToInt32(reader["Id"]),
            Titre = reader["Titre"].ToString(),
            Description = reader["Description"]?.ToString(),
            DateDebut = (DateTime)reader["DateDebut"],
            DateFin = (DateTime)reader["DateFin"],
            Status = reader["Status"].ToString(),
            DateCreation = (DateTime)reader["DateCreation"]
        };
    }

    private static Formation MapFormationWithCounts(DbDataReader reader)
    {
        var formation = MapFormation(reader);
        formation.NbApprenants = Convert.ToInt32(reader["NbApprenants"]);
        formation.NbModules = Convert.ToInt32(reader["NbModules"]);
        return formation;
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
