using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class ProductFormWindow : Window
{
    public ProductFormWindow()
    {
        InitializeComponent();

        LoadCategories();
    }

    private void LoadCategories()
    {
        using var db = new StudioFlowDbContext();

        var categories = db.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToList();

        CategoryComboBox.ItemsSource = categories;
        CategoryComboBox.DisplayMemberPath = "Name";
        CategoryComboBox.SelectedValuePath = "Id";
    }

    private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
    {
        var categoryWindow = new CategoryFormWindow
        {
            Owner = this
        };

        bool? result = categoryWindow.ShowDialog();

        if (result == true)
        {
            LoadCategories();
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
        {
            MessageBox.Show(
                "Ürün adı zorunludur.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            ProductNameTextBox.Focus();
            return;
        }

        if (CategoryComboBox.SelectedValue == null)
        {
            MessageBox.Show(
                "Lütfen bir kategori seçin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            CategoryComboBox.Focus();
            return;
        }

        if (!int.TryParse(CurrentStockTextBox.Text, out int currentStock) ||
            currentStock < 0)
        {
            MessageBox.Show(
                "Mevcut stok 0 veya daha büyük bir tam sayı olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            CurrentStockTextBox.Focus();
            return;
        }

        if (!int.TryParse(MinimumStockTextBox.Text, out int minimumStock) ||
            minimumStock < 0)
        {
            MessageBox.Show(
                "Minimum stok 0 veya daha büyük bir tam sayı olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            MinimumStockTextBox.Focus();
            return;
        }

        if (!decimal.TryParse(PurchasePriceTextBox.Text, out decimal purchasePrice) ||
            purchasePrice < 0)
        {
            MessageBox.Show(
                "Alış fiyatı geçerli bir değer olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            PurchasePriceTextBox.Focus();
            return;
        }

        if (!decimal.TryParse(SalePriceTextBox.Text, out decimal salePrice) ||
            salePrice < 0)
        {
            MessageBox.Show(
                "Satış fiyatı geçerli bir değer olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            SalePriceTextBox.Focus();
            return;
        }

        var selectedUnit =
            (UnitComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

        using var db = new StudioFlowDbContext();

        var product = new Product
        {
            ProductName = ProductNameTextBox.Text.Trim(),
            CategoryId = (int)CategoryComboBox.SelectedValue,
            Unit = selectedUnit ?? "Adet",
            CurrentStock = currentStock,
            MinimumStock = minimumStock,
            PurchasePrice = purchasePrice,
            SalePrice = salePrice,
            Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim(),
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        db.Products.Add(product);

        if (currentStock > 0)
        {
            var stockMovement = new StockMovement
            {
                Product = product,
                MovementType = StockMovementType.Entry,
                Quantity = currentStock,
                Description = "İlk stok girişi",
                Date = DateTime.Now
            };

            db.StockMovements.Add(stockMovement);
        }

        db.SaveChanges();

        MessageBox.Show(
            "Ürün başarıyla kaydedildi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}