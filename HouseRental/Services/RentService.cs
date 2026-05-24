using HouseRental.Models;
using HouseRental.Repositories;

namespace HouseRental.Services;

public class RentService
{
    private readonly IRentRepository _repo;
    public RentService() => _repo = new RentRepository();

    public List<Rent> GetAll() => _repo.GetAll();
    public List<Rent> GetByMonth(int year, int month) => _repo.GetByMonth(year, month);
    public Rent? GetById(int id) => _repo.GetById(id);
    public decimal GetTotalCollected() => _repo.GetTotalCollected();
    public int GetCount() => _repo.GetCount();

    public (bool Success, string Message) Add(int apartmentId, int tenantId, string amountStr, DateTime date)
    {
        if (apartmentId <= 0) return (false, "Please select an apartment.");
        if (tenantId <= 0) return (false, "Please select a tenant.");
        if (!decimal.TryParse(amountStr, out var amount)) return (false, "Invalid amount.");
        _repo.Add(new Rent { ApartmentId = apartmentId, TenantId = tenantId, Amount = amount, Date = date });
        return (true, "Rent added successfully.");
    }

    public (bool Success, string Message) Update(int id, int apartmentId, int tenantId, string amountStr, DateTime date)
    {
        if (apartmentId <= 0) return (false, "Please select an apartment.");
        if (tenantId <= 0) return (false, "Please select a tenant.");
        if (!decimal.TryParse(amountStr, out var amount)) return (false, "Invalid amount.");
        _repo.Update(new Rent { Id = id, ApartmentId = apartmentId, TenantId = tenantId, Amount = amount, Date = date });
        return (true, "Rent updated successfully.");
    }

    public (bool Success, string Message) Delete(int id)
    {
        _repo.Delete(id);
        return (true, "Rent record deleted.");
    }
}
