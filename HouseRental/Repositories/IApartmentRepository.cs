using HouseRental.Models;

namespace HouseRental.Repositories;

public interface IApartmentRepository
{
    List<Apartment> GetAll();
    Apartment? GetById(int id);
    void Add(Apartment apartment);
    void Update(Apartment apartment);
    void Delete(int id);
    int GetCount();
}
