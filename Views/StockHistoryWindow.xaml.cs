using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class StockHistoryWindow : Window
{
    private readonly int _productId;

    public StockHistoryWindow(int productId)
    {
        InitializeComponent();

        _productId = productId;

        LoadHistory();
    }

    private void LoadHistory()
    {
        using var db = new StudioFlowDbContext();

        var product = db.Products.FirstOrDefault(p => p.Id == _productId);

        if (product == null)
        {
            MessageBox.Show(
                "Ürün bulunamadı.",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Close();
            return;
        }

        ProductNameTextBlock.Text = product.ProductName;

        CurrentStockTextBlock.Text =
            $"Mevcut stok: {product.CurrentStock} {product.Unit}";

        var movements = db.StockMovements
            .Where(m => m.ProductId == _productId)
            .OrderByDescending(m => m.Date)
            .ToList()
            .Select(m => new
            {
                m.Date,
                MovementTypeDisplay =
                    m.MovementType == StockMovementType.Entry
                        ? "Stok Girişi"
                        : "Stok Çıkışı",
                m.Quantity,
                m.Description
            })
            .ToList();

        MovementsDataGrid.ItemsSource = movements;
    }
}