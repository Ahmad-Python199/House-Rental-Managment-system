using HouseRental.Database;
using HouseRental.Models;

namespace HouseRental.Repositories;

public class RentRepository : IRentRepository
{
    private Rent MapRent(Microsoft.Data.Sqlite.SqliteDataReader r) => new Rent
    {
        Id = r.GetInt32(0),
        ApartmentId = r.IsDBNull(1) ? 0 : r.GetInt32(1),
        TenantId = r.IsDBNull(2) ? 0 : r.GetInt32(2),
        Amount = r.IsDBNull(3) ? 0 : Convert.ToDecimal(r.GetValue(3)),
        Date = r.IsDBNull(4) ? DateTime.Today : DateTime.Parse(r.GetString(4)),
        ApartmentName = r.IsDBNull(5) ? "" : r.GetString(5),
        TenantName = r.IsDBNull(6) ? "" : r.GetString(6)
    };

    private const string SelectQuery = @"SELECT r.Id, r.ApartmentId, r.TenantId, r.Amount, r.Date,
        COALESCE(a.Name,'') as ApartmentName, COALESCE(t.Name,'') as TenantName
        FROM Rents r
        LEFT JOIN Apartments a ON r.ApartmentId = a.Id
        LEFT JOIN Tenants t ON r.TenantId = t.Id";

    public List<Rent> GetAll()
    {
        var list = new List<Rent>();
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = SelectQuery + " ORDER BY r.Id DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapRent(r));
        return list;
    }

    public List<Rent> GetByMonth(int year, int month)
    {
        var list = new List<Rent>();
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = SelectQuery + " WHERE strftime('%Y', r.Date)=@y AND strftime('%m', r.Date)=@m ORDER BY r.Date";
        cmd.Parameters.AddWithValue("@y", year.ToString("D4"));
        cmd.Parameters.AddWithValue("@m", month.ToString("D2"));
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapRent(r));
        return list;
    }

    public Rent? GetById(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = SelectQuery + " WHERE r.Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (r.Read()) return MapRent(r);
        return null;
    }

    public void Add(Rent rent)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Rents (ApartmentId, TenantId, Amount, Date) VALUES (@a,@t,@am,@d)";
        cmd.Parameters.AddWithValue("@a", rent.ApartmentId);
        cmd.Parameters.AddWithValue("@t", rent.TenantId);
        cmd.Parameters.AddWithValue("@am", (double)rent.Amount);
        cmd.Parameters.AddWithValue("@d", rent.Date.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();
    }

    public void Update(Rent rent)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Rents SET ApartmentId=@a,TenantId=@t,Amount=@am,Date=@d WHERE Id=@id";
        cmd.Parameters.AddWithValue("@a", rent.ApartmentId);
        cmd.Parameters.AddWithValue("@t", rent.TenantId);
        cmd.Parameters.AddWithValue("@am", (double)rent.Amount);
        cmd.Parameters.AddWithValue("@d", rent.Date.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@id", rent.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Rents WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public decimal GetTotalCollected()
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COALESCE(SUM(Amount),0) FROM Rents";
        return Convert.ToDecimal(cmd.ExecuteScalar() ?? 0L);
    }

    public int GetCount()
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Rents";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
