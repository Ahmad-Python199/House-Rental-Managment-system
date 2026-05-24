using HouseRental.Models;

namespace HouseRental.Repositories;

public interface IRentRepository
{
    List<Rent> GetAll();
    List<Rent> GetByMonth(int year, int month);
    Rent? GetById(int id);
    void Add(Rent rent);
    void Update(Rent rent);
    void Delete(int id);
    decimal GetTotalCollected();
    int GetCount();
}
