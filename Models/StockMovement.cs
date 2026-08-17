namespace StudioFlow.Models;

public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public StockMovementType MovementType { get; set; }

    public int Quantity { get; set; }

    public string? Description { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;
}

public enum StockMovementType
{
    Entry,
    Exit
}