using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class StockMovementWindow : Window
{
    private readonly int _productId;

    public StockMovementWindow(int productId)
    {
        InitializeComponent();

        _productId = productId;

        LoadProduct();
    }

    private void LoadProduct()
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
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Miktar kontrolü
        if (!int.TryParse(QuantityTextBox.Text, out int quantity) ||
            quantity <= 0)
        {
            MessageBox.Show(
                "Miktar 0'dan büyük bir tam sayı olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            QuantityTextBox.Focus();
            return;
        }

        using var db = new StudioFlowDbContext();

        var product = db.Products.FirstOrDefault(p => p.Id == _productId);

        if (product == null)
        {
            MessageBox.Show(
                "Ürün bulunamadı.",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return;
        }

        // 0 = Stok Girişi
        // 1 = Stok Çıkışı
        bool isEntry = MovementTypeComboBox.SelectedIndex == 0;

        // Stok çıkışında mevcut stoktan fazla çıkış yapılmasını engelle
        if (!isEntry && quantity > product.CurrentStock)
        {
            MessageBox.Show(
                $"Yetersiz stok!\n\nMevcut stok: {product.CurrentStock} {product.Unit}\nÇıkış miktarı: {quantity} {product.Unit}",
                "Stok Yetersiz",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        // Stok miktarını güncelle
        if (isEntry)
        {
            product.CurrentStock += quantity;
        }
        else
        {
            product.CurrentStock -= quantity;
        }

        product.UpdatedAt = DateTime.Now;

        // Hareket kaydı oluştur
        var movement = new StockMovement
        {
            ProductId = product.Id,
            MovementType = isEntry
                ? StockMovementType.Entry
                : StockMovementType.Exit,
            Quantity = quantity,
            Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim(),
            Date = DateTime.Now
        };

        db.StockMovements.Add(movement);

        // Hem ürün hem hareket kaydını SQLite'a kaydet
        db.SaveChanges();

        MessageBox.Show(
            "Stok hareketi başarıyla kaydedildi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}