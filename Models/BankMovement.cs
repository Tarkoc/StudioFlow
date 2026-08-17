namespace StudioFlow.Models;

public enum BankMovementType
{
    Entry,
    Exit
}

public class BankMovement
{
    public int Id { get; set; }

    public int BankAccountId { get; set; }

    public BankAccount? BankAccount { get; set; }

    public BankMovementType MovementType { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}