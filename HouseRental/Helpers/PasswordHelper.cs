using System.Security.Cryptography;
using System.Text;

namespace HouseRental.Helpers;

public static class PasswordHelper
{
    public static string Hash(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password + "HouseRental_Salt_2024");
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public static bool Verify(string password, string hash)
        => Hash(password) == hash;
}
