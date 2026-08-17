namespace StudioFlow.Models;

public class BankAccount
{
    public int Id { get; set; }

    public string BankName { get; set; } = string.Empty;

    public string AccountName { get; set; } = string.Empty;

    public string? IBAN { get; set; }

    public decimal Balance { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}