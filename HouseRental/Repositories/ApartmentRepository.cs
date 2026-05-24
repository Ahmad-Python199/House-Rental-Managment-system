using HouseRental.Database;
using HouseRental.Models;

namespace HouseRental.Repositories;

public class ApartmentRepository : IApartmentRepository
{
    public List<Apartment> GetAll()
    {
        var list = new List<Apartment>();
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT a.Id, a.Name, a.Address, a.Type, a.Cost, a.OwnerId,
                            COALESCE(l.Name,'') as OwnerName
                            FROM Apartments a
                            LEFT JOIN Landlords l ON a.OwnerId = l.Id
                            ORDER BY a.Id DESC";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Apartment
            {
                Id        = r.GetInt32(0),
                Name      = r.GetString(1),
                Address   = r.IsDBNull(2) ? "" : r.GetString(2),
                Type      = r.IsDBNull(3) ? "" : r.GetString(3),
                Cost      = r.IsDBNull(4) ? 0 : Convert.ToDecimal(r.GetValue(4)),
                OwnerId   = r.IsDBNull(5) ? 0 : r.GetInt32(5),
                OwnerName = r.GetString(6)
            });
        return list;
    }

    public Apartment? GetById(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT a.Id, a.Name, a.Address, a.Type, a.Cost, a.OwnerId,
                            COALESCE(l.Name,'') as OwnerName
                            FROM Apartments a
                            LEFT JOIN Landlords l ON a.OwnerId = l.Id
                            WHERE a.Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (r.Read())
            return new Apartment
            {
                Id        = r.GetInt32(0),
                Name      = r.GetString(1),
                Address   = r.IsDBNull(2) ? "" : r.GetString(2),
                Type      = r.IsDBNull(3) ? "" : r.GetString(3),
                Cost      = r.IsDBNull(4) ? 0 : Convert.ToDecimal(r.GetValue(4)),
                OwnerId   = r.IsDBNull(5) ? 0 : r.GetInt32(5),
                OwnerName = r.GetString(6)
            };
        return null;
    }

    public void Add(Apartment a)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO Apartments (Name, Address, Type, Cost, OwnerId) VALUES (@n,@ad,@t,@c,@o)";
        cmd.Parameters.AddWithValue("@n",  a.Name);
        cmd.Parameters.AddWithValue("@ad", a.Address);
        cmd.Parameters.AddWithValue("@t",  a.Type);
        cmd.Parameters.AddWithValue("@c",  (double)a.Cost);
        cmd.Parameters.AddWithValue("@o",  a.OwnerId == 0 ? DBNull.Value : a.OwnerId);
        cmd.ExecuteNonQuery();
    }

    public void Update(Apartment a)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Apartments SET Name=@n,Address=@ad,Type=@t,Cost=@c,OwnerId=@o WHERE Id=@id";
        cmd.Parameters.AddWithValue("@n",  a.Name);
        cmd.Parameters.AddWithValue("@ad", a.Address);
        cmd.Parameters.AddWithValue("@t",  a.Type);
        cmd.Parameters.AddWithValue("@c",  (double)a.Cost);
        cmd.Parameters.AddWithValue("@o",  a.OwnerId == 0 ? DBNull.Value : a.OwnerId);
        cmd.Parameters.AddWithValue("@id", a.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Apartments WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public int GetCount()
    {
        using var conn = DatabaseManager.GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM Apartments";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
