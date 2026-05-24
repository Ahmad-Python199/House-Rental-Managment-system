using HouseRental.Models;
using HouseRental.Repositories;
using Microsoft.Data.Sqlite;

namespace HouseRental.Services;

public class ApartmentService
{
    private readonly IApartmentRepository _repo;
    public ApartmentService() => _repo = new ApartmentRepository();

    public List<Apartment> GetAll() => _repo.GetAll();
    public Apartment? GetById(int id) => _repo.GetById(id);
    public int GetCount() => _repo.GetCount();

    public (bool Success, string Message) Add(string name, string address, string type, string costStr, int ownerId)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        if (!decimal.TryParse(costStr, out var cost)) return (false, "Invalid cost amount.");
        _repo.Add(new Apartment { Name = name.Trim(), Address = address.Trim(), Type = type.Trim(), Cost = cost, OwnerId = ownerId });
        return (true, "Apartment added successfully.");
    }

    public (bool Success, string Message) Update(int id, string name, string address, string type, string costStr, int ownerId)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        if (!decimal.TryParse(costStr, out var cost)) return (false, "Invalid cost amount.");
        _repo.Update(new Apartment { Id = id, Name = name.Trim(), Address = address.Trim(), Type = type.Trim(), Cost = cost, OwnerId = ownerId });
        return (true, "Apartment updated successfully.");
    }

    public (bool Success, string Message) Delete(int id)
    {
        try
        {
            _repo.Delete(id);
            return (true, "Apartment deleted.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return (false, "Cannot delete: This apartment has linked rent records. Remove rents first.");
        }
        catch (Exception ex)
        {
            return (false, $"Delete failed: {ex.Message}");
        }
    }
}
