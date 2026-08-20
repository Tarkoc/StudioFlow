namespace StudioFlow.Models;

public class Settings
{
    public int Id { get; set; }

    public string StudioName { get; set; } = "StudioFlow";

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string Currency { get; set; } = "₺";

    public decimal TaxRate { get; set; } = 20;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}