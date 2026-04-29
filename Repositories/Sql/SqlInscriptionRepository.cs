using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlInscriptionRepository : IInscriptionRepository
{
    private readonly string _connStr;

    public SqlInscriptionRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Inscription> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT i.*, f.Titre AS NomFormation, u.Nom AS NomApprenant, 
                   u.Prenom AS PrenomApprenant, u.Email AS EmailApprenant
            FROM Inscription i
            JOIN Formation f ON i.FormationId = f.Id
            JOIN Utilisateur u ON i.ApprenantId = u.Id
            WHERE i.Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapInscription(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Inscription>> GetAllAsync()
    {
        const string sql = @"
            SELECT i.*, f.Titre AS NomFormation, u.Nom AS NomApprenant, 
                   u.Prenom AS PrenomApprenant, u.Email AS EmailApprenant
            FROM Inscription i
            JOIN Formation f ON i.FormationId = f.Id
            JOIN Utilisateur u ON i.ApprenantId = u.Id
            ORDER BY f.Titre, u.Nom";

        var list = new List<Inscription>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapInscription(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Inscription>> GetByFormationAsync(int formationId)
    {
        const string sql = @"
            SELECT i.*, f.Titre AS NomFormation, u.Nom AS NomApprenant, 
                   u.Prenom AS PrenomApprenant, u.Email AS EmailApprenant
            FROM Inscription i
            JOIN Formation f ON i.FormationId = f.Id
            JOIN Utilisateur u ON i.ApprenantId = u.Id
            WHERE i.FormationId = @formationId
            ORDER BY i.Statut DESC, u.Nom";

        var list = new List<Inscription>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@formationId", formationId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapInscription(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Inscription>> GetByApprenantAsync(int apprenantId)
    {
        const string sql = @"
            SELECT i.*, f.Titre AS NomFormation, u.Nom AS NomApprenant, 
                   u.Prenom AS PrenomApprenant, u.Email AS EmailApprenant
            FROM Inscription i
            JOIN Formation f ON i.FormationId = f.Id
            JOIN Utilisateur u ON i.ApprenantId = u.Id
            WHERE i.ApprenantId = @apprenantId
            ORDER BY f.DateDebut DESC";

        var list = new List<Inscription>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@apprenantId", apprenantId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapInscription(reader));
        }
        return list;
    }

    public async Task<IEnumerable<Inscription>> GetByStatutAsync(string statut)
    {
        const string sql = @"
            SELECT i.*, f.Titre AS NomFormation, u.Nom AS NomApprenant, 
                   u.Prenom AS PrenomApprenant, u.Email AS EmailApprenant
            FROM Inscription i
            JOIN Formation f ON i.FormationId = f.Id
            JOIN Utilisateur u ON i.ApprenantId = u.Id
            WHERE i.Statut = @statut
            ORDER BY i.DateInscription DESC";

        var list = new List<Inscription>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@statut", statut);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapInscription(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Inscription inscription)
    {
        const string sql = @"
            INSERT INTO Inscription (FormationId, ApprenantId, DateInscription, Statut)
            VALUES (@formationId, @apprenantId, @dateInscription, @statut);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@formationId", inscription.FormationId);
        cmd.Parameters.AddWithValue("@apprenantId", inscription.ApprenantId);
        cmd.Parameters.AddWithValue("@dateInscription", DateTime.Now);
        cmd.Parameters.AddWithValue("@statut", inscription.Statut ?? "En attente");

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Inscription inscription)
    {
        const string sql = @"
            UPDATE Inscription
            SET FormationId = @formationId, ApprenantId = @apprenantId, 
                DateInscription = @dateInscription, Statut = @statut
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", inscription.Id);
        cmd.Parameters.AddWithValue("@formationId", inscription.FormationId);
        cmd.Parameters.AddWithValue("@apprenantId", inscription.ApprenantId);
        cmd.Parameters.AddWithValue("@dateInscription", inscription.DateInscription);
        cmd.Parameters.AddWithValue("@statut", inscription.Statut ?? "En attente");

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Inscription WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Inscription WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    private static Inscription MapInscription(DbDataReader reader)
    {
        return new Inscription
        {
            Id = Convert.ToInt32(reader["Id"]),
            FormationId = Convert.ToInt32(reader["FormationId"]),
            ApprenantId = Convert.ToInt32(reader["ApprenantId"]),
            DateInscription = (DateTime)reader["DateInscription"],
            Statut = reader["Statut"].ToString(),
            NomFormation = reader["NomFormation"].ToString(),
            NomApprenant = reader["NomApprenant"].ToString(),
            PrenomApprenant = reader["PrenomApprenant"].ToString(),
            EmailApprenant = reader["EmailApprenant"].ToString()
        };
    }
}
