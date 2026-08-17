using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;

namespace StudioFlow.Views;

public partial class ProductEditWindow : Window
{
    private readonly int _productId;

    public ProductEditWindow(int productId)
    {
        InitializeComponent();

        _productId = productId;

        LoadCategories();
        LoadProduct();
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

        ProductNameTextBox.Text = product.ProductName;

        CategoryComboBox.SelectedValue = product.CategoryId;

        CurrentStockTextBlock.Text =
            $"{product.CurrentStock} {product.Unit}";

        MinimumStockTextBox.Text =
            product.MinimumStock.ToString();

        PurchasePriceTextBox.Text =
            product.PurchasePrice.ToString("0.##");

        SalePriceTextBox.Text =
            product.SalePrice.ToString("0.##");

        DescriptionTextBox.Text =
            product.Description ?? string.Empty;

        SelectUnit(product.Unit);
    }

    private void SelectUnit(string unit)
    {
        foreach (ComboBoxItem item in UnitComboBox.Items)
        {
            if (item.Content?.ToString() == unit)
            {
                UnitComboBox.SelectedItem = item;
                return;
            }
        }

        UnitComboBox.SelectedIndex = 0;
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

        if (!int.TryParse(
                MinimumStockTextBox.Text,
                out int minimumStock) ||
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

        if (!decimal.TryParse(
                PurchasePriceTextBox.Text,
                out decimal purchasePrice) ||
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

        if (!decimal.TryParse(
                SalePriceTextBox.Text,
                out decimal salePrice) ||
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

        var selectedUnit =
            (UnitComboBox.SelectedItem as ComboBoxItem)
            ?.Content?.ToString() ?? "Adet";

        product.ProductName = ProductNameTextBox.Text.Trim();
        product.CategoryId = (int)CategoryComboBox.SelectedValue;
        product.Unit = selectedUnit;
        product.MinimumStock = minimumStock;
        product.PurchasePrice = purchasePrice;
        product.SalePrice = salePrice;
        product.Description =
            string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim();

        product.UpdatedAt = DateTime.Now;

        db.SaveChanges();

        MessageBox.Show(
            "Ürün bilgileri başarıyla güncellendi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}