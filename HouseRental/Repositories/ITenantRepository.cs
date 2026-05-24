using HouseRental.Models;

namespace HouseRental.Repositories;

public interface ITenantRepository
{
    List<Tenant> GetAll();
    Tenant? GetById(int id);
    void Add(Tenant tenant);
    void Update(Tenant tenant);
    void Delete(int id);
    int GetCount();
}
