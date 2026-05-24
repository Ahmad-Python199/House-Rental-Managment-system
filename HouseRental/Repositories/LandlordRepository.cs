using HouseRental.Database;
using HouseRental.Models;

namespace HouseRental.Repositories;

public class LandlordRepository : ILandlordRepository
{
    public List<Landlord> GetAll()
    {
        var list = new List<Landlord>();
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Phone, Gender FROM Landlords ORDER BY Id DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Landlord { Id = r.GetInt32(0), Name = r.GetString(1), Phone = r.IsDBNull(2) ? "" : r.GetString(2), Gender = r.IsDBNull(3) ? "" : r.GetString(3) });
        return list;
    }

    public Landlord? GetById(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Phone, Gender FROM Landlords WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (r.Read()) return new Landlord { Id = r.GetInt32(0), Name = r.GetString(1), Phone = r.IsDBNull(2) ? "" : r.GetString(2), Gender = r.IsDBNull(3) ? "" : r.GetString(3) };
        return null;
    }

    public void Add(Landlord l)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Landlords (Name, Phone, Gender) VALUES (@n, @p, @g)";
        cmd.Parameters.AddWithValue("@n", l.Name);
        cmd.Parameters.AddWithValue("@p", l.Phone);
        cmd.Parameters.AddWithValue("@g", l.Gender);
        cmd.ExecuteNonQuery();
    }

    public void Update(Landlord l)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Landlords SET Name=@n, Phone=@p, Gender=@g WHERE Id=@id";
        cmd.Parameters.AddWithValue("@n", l.Name);
        cmd.Parameters.AddWithValue("@p", l.Phone);
        cmd.Parameters.AddWithValue("@g", l.Gender);
        cmd.Parameters.AddWithValue("@id", l.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Landlords WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public int GetCount()
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Landlords";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
