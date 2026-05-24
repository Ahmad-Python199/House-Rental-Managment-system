using HouseRental.Models;

namespace HouseRental.Repositories;

public interface ILandlordRepository
{
    List<Landlord> GetAll();
    Landlord? GetById(int id);
    void Add(Landlord landlord);
    void Update(Landlord landlord);
    void Delete(int id);
    int GetCount();
}
