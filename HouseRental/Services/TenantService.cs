using HouseRental.Models;
using HouseRental.Repositories;
using Microsoft.Data.Sqlite;

namespace HouseRental.Services;

public class TenantService
{
    private readonly ITenantRepository _repo;
    public TenantService() => _repo = new TenantRepository();

    public List<Tenant> GetAll() => _repo.GetAll();
    public Tenant? GetById(int id) => _repo.GetById(id);
    public int GetCount() => _repo.GetCount();

    public (bool Success, string Message) Add(string name, string phone, string status)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        _repo.Add(new Tenant { Name = name.Trim(), Phone = phone.Trim(), Status = status.Trim() });
        return (true, "Tenant added successfully.");
    }

    public (bool Success, string Message) Update(int id, string name, string phone, string status)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.");
        _repo.Update(new Tenant { Id = id, Name = name.Trim(), Phone = phone.Trim(), Status = status.Trim() });
        return (true, "Tenant updated successfully.");
    }

    public (bool Success, string Message) Delete(int id)
    {
        try
        {
            _repo.Delete(id);
            return (true, "Tenant deleted.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            return (false, "Cannot delete: This tenant has linked rent records. Remove rents first.");
        }
        catch (Exception ex)
        {
            return (false, $"Delete failed: {ex.Message}");
        }
    }
}
