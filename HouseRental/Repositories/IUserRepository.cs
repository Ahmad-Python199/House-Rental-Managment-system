using HouseRental.Models;

namespace HouseRental.Repositories;

public interface IUserRepository
{
    User? GetByUsername(string username);
    void Add(User user);
    bool UsernameExists(string username);
}
