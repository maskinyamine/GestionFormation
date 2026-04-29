using System.Data.Common;
using System.Data;
using MySql.Data.MySqlClient;
using GestionFormation.Models;
using GestionFormation.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GestionFormation.Repositories.Sql;

public class SqlUtilisateurRepository : IUtilisateurRepository
{
    private readonly string _connStr;

    public SqlUtilisateurRepository(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection");
    }

    public async Task<Utilisateur> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Utilisateur WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapUtilisateur(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Utilisateur>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Utilisateur ORDER BY Nom, Prenom";

        var list = new List<Utilisateur>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapUtilisateur(reader));
        }
        return list;
    }

    public async Task<Utilisateur> GetByEmailAsync(string email)
    {
        const string sql = "SELECT * FROM Utilisateur WHERE Email = @email";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", email);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapUtilisateur(reader);
        }
        return null;
    }

    public async Task<IEnumerable<Utilisateur>> GetByRoleAsync(string role)
    {
        const string sql = "SELECT * FROM Utilisateur WHERE Role = @role ORDER BY Nom, Prenom";

        var list = new List<Utilisateur>();

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@role", role);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapUtilisateur(reader));
        }
        return list;
    }

    public async Task<int> CreateAsync(Utilisateur utilisateur)
    {
        const string sql = @"
            INSERT INTO Utilisateur (Nom, Prenom, Email, PasswordHash, Role, DateCreation, Actif)
            VALUES (@nom, @prenom, @email, @passwordHash, @role, @dateCreation, @actif);
            SELECT LAST_INSERT_ID();";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@nom", utilisateur.Nom);
        cmd.Parameters.AddWithValue("@prenom", utilisateur.Prenom);
        cmd.Parameters.AddWithValue("@email", utilisateur.Email);
        cmd.Parameters.AddWithValue("@passwordHash", utilisateur.PasswordHash);
        cmd.Parameters.AddWithValue("@role", utilisateur.Role);
        cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);
        cmd.Parameters.AddWithValue("@actif", utilisateur.Actif);

        await conn.OpenAsync();
        var result = await cmd.ExecuteScalarAsync();

        return result != null ? Convert.ToInt32(result) : 0;
    }

    public async Task<bool> UpdateAsync(Utilisateur utilisateur)
    {
        const string sql = @"
            UPDATE Utilisateur
            SET Nom = @nom, Prenom = @prenom, Email = @email, 
                PasswordHash = @passwordHash, Role = @role, Actif = @actif
            WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", utilisateur.Id);
        cmd.Parameters.AddWithValue("@nom", utilisateur.Nom);
        cmd.Parameters.AddWithValue("@prenom", utilisateur.Prenom);
        cmd.Parameters.AddWithValue("@email", utilisateur.Email);
        cmd.Parameters.AddWithValue("@passwordHash", utilisateur.PasswordHash);
        cmd.Parameters.AddWithValue("@role", utilisateur.Role);
        cmd.Parameters.AddWithValue("@actif", utilisateur.Actif);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Utilisateur WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var rowsAffected = await cmd.ExecuteNonQueryAsync();

        return rowsAffected > 0;
    }

    public async Task<bool> ExisteAsync(int id)
    {
        const string sql = "SELECT COUNT(*) FROM Utilisateur WHERE Id = @id";

        using var conn = new MySqlConnection(_connStr);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

        return count > 0;
    }

    private static Utilisateur MapUtilisateur(DbDataReader reader)
    {
        return new Utilisateur
        {
            Id = Convert.ToInt32(reader["Id"]),
            Nom = reader["Nom"].ToString(),
            Prenom = reader["Prenom"].ToString(),
            Email = reader["Email"].ToString(),
            PasswordHash = reader["PasswordHash"].ToString(),
            Role = reader["Role"].ToString(),
            DateCreation = (DateTime)reader["DateCreation"],
            Actif = Convert.ToBoolean(reader["Actif"])
        };
    }
}
