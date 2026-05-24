using Microsoft.Data.Sqlite;

namespace HouseRental.Database;

public static class DatabaseManager
{
    private static readonly string DbPath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "HouseRental.db");

    public static string ConnectionString => $"Data Source={DbPath}";

    public static void Initialize()
    {
        using var conn = GetConnection();
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Landlords (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Phone TEXT,
                Gender TEXT
            );
            CREATE TABLE IF NOT EXISTS Tenants (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Phone TEXT,
                Status TEXT
            );
            CREATE TABLE IF NOT EXISTS Apartments (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Address TEXT,
                Type TEXT,
                Cost REAL,
                OwnerId INTEGER,
                FOREIGN KEY(OwnerId) REFERENCES Landlords(Id)
            );
            CREATE TABLE IF NOT EXISTS Rents (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ApartmentId INTEGER,
                TenantId INTEGER,
                Amount REAL,
                Date TEXT,
                FOREIGN KEY(ApartmentId) REFERENCES Apartments(Id),
                FOREIGN KEY(TenantId) REFERENCES Tenants(Id)
            );";
        cmd.ExecuteNonQuery();
    }

    public static SqliteConnection GetConnection()
        => new SqliteConnection(ConnectionString);
}
