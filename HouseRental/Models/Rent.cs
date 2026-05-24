namespace HouseRental.Models;

public class Rent
{
    public int Id { get; set; }
    public int ApartmentId { get; set; }
    public int TenantId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string ApartmentName { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
}
