using HouseRental.Database;
using HouseRental.Models;

namespace HouseRental.Repositories;

public class TenantRepository : ITenantRepository
{
    public List<Tenant> GetAll()
    {
        var list = new List<Tenant>();
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Phone, Status FROM Tenants ORDER BY Id DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Tenant { Id = r.GetInt32(0), Name = r.GetString(1), Phone = r.IsDBNull(2) ? "" : r.GetString(2), Status = r.IsDBNull(3) ? "" : r.GetString(3) });
        return list;
    }

    public Tenant? GetById(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Phone, Status FROM Tenants WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (r.Read()) return new Tenant { Id = r.GetInt32(0), Name = r.GetString(1), Phone = r.IsDBNull(2) ? "" : r.GetString(2), Status = r.IsDBNull(3) ? "" : r.GetString(3) };
        return null;
    }

    public void Add(Tenant t)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Tenants (Name, Phone, Status) VALUES (@n, @p, @s)";
        cmd.Parameters.AddWithValue("@n", t.Name);
        cmd.Parameters.AddWithValue("@p", t.Phone);
        cmd.Parameters.AddWithValue("@s", t.Status);
        cmd.ExecuteNonQuery();
    }

    public void Update(Tenant t)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Tenants SET Name=@n, Phone=@p, Status=@s WHERE Id=@id";
        cmd.Parameters.AddWithValue("@n", t.Name);
        cmd.Parameters.AddWithValue("@p", t.Phone);
        cmd.Parameters.AddWithValue("@s", t.Status);
        cmd.Parameters.AddWithValue("@id", t.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Tenants WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public int GetCount()
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Tenants";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
