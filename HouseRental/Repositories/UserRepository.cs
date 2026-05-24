using HouseRental.Database;
using HouseRental.Models;
using Microsoft.Data.Sqlite;

namespace HouseRental.Repositories;

public class UserRepository : IUserRepository
{
    public User? GetByUsername(string username)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Username, PasswordHash FROM Users WHERE Username = @u";
        cmd.Parameters.AddWithValue("@u", username);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return new User { Id = reader.GetInt32(0), Username = reader.GetString(1), PasswordHash = reader.GetString(2) };
        return null;
    }

    public void Add(User user)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Users (Username, PasswordHash) VALUES (@u, @p)";
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@p", user.PasswordHash);
        cmd.ExecuteNonQuery();
    }

    public bool UsernameExists(string username)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @u";
        cmd.Parameters.AddWithValue("@u", username);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }
}
