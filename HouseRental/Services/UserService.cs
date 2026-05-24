using HouseRental.Helpers;
using HouseRental.Models;
using HouseRental.Repositories;

namespace HouseRental.Services;

public class UserService
{
    private readonly IUserRepository _repo;
    public UserService() => _repo = new UserRepository();

    public bool Login(string username, string password)
    {
        var user = _repo.GetByUsername(username);
        if (user == null) return false;
        return PasswordHelper.Verify(password, user.PasswordHash);
    }

    public (bool Success, string Message) Register(string username, string password, string confirm)
    {
        if (string.IsNullOrWhiteSpace(username)) return (false, "Username is required.");
        if (string.IsNullOrWhiteSpace(password)) return (false, "Password is required.");
        if (password != confirm) return (false, "Passwords do not match.");
        if (_repo.UsernameExists(username)) return (false, "Username already exists.");
        _repo.Add(new User { Username = username, PasswordHash = PasswordHelper.Hash(password) });
        return (true, "Account created successfully!");
    }
}
