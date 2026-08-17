namespace StudioFlow.Models;

public enum CashTransactionType
{
    Income,
    Expense
}

public class CashTransaction
{
    public int Id { get; set; }

    public CashTransactionType TransactionType { get; set; }

    public decimal Amount { get; set; }

    public string Category { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}