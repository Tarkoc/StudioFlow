using System.ComponentModel.DataAnnotations.Schema;

namespace StudioFlow.Models;

public class Product
{
    public int Id { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public string Unit { get; set; } = "Adet";

    public int CurrentStock { get; set; }

    public int MinimumStock { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [NotMapped]
    public string StockStatus
    {
        get
        {
            if (MinimumStock <= 0)
                return "Normal";

            if (CurrentStock < MinimumStock)
                return "Kritik";

            if (CurrentStock == MinimumStock)
                return "Düşük";

            return "Normal";
        }
    }
}