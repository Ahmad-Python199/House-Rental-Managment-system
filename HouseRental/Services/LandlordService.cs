using HouseRental.Models;
using HouseRental.Repositories;
using Microsoft.Data.Sqlite;

namespace HouseRental.Services;

public class LandlordService
{
    private readonly ILandlordRepository _repo;
    public LandlordService() => _repo = new LandlordRepository();

    public List<Landlord> GetAll() => _repo.GetAll();
    public Landlord? GetById(int id) => _repo.GetById(id);
    public int GetCount() => _repo.GetCount();

    public (bool Success, string Message) Add(string name, string phone, string gender)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        _repo.Add(new Landlord { Name = name.Trim(), Phone = phone.Trim(), Gender = gender.Trim() });
        return (true, "Landlord added successfully.");
    }

    public (bool Success, string Message) Update(int id, string name, string phone, string gender)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        _repo.Update(new Landlord { Id = id, Name = name.Trim(), Phone = phone.Trim(), Gender = gender.Trim() });
        return (true, "Landlord updated successfully.");
    }

    public (bool Success, string Message) Delete(int id)
    {
        try
        {
            _repo.Delete(id);
            return (true, "Landlord deleted.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return (false, "Cannot delete: This landlord has linked apartments. Remove apartments first.");
        }
        catch (Exception ex)
        {
            return (false, $"Delete failed: {ex.Message}");
        }
    }
}
