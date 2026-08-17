using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class StockView : UserControl
{
    public StockView()
    {
        InitializeComponent();

        LoadProducts();
    }

    private void LoadProducts()
    {
        using var db = new StudioFlowDbContext();

        var products = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderBy(p => p.ProductName)
            .ToList();

        ProductsDataGrid.ItemsSource = products;
    }

    private void AddProductButton_Click(object sender, RoutedEventArgs e)
    {
        var productWindow = new ProductFormWindow
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = productWindow.ShowDialog();

        if (result == true)
        {
            LoadProducts();
        }
    }
    private void DeactivateProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not Product product)
        {
            return;
        }

        var result = MessageBox.Show(
            $"'{product.ProductName}' ürününü pasifleştirmek istediğinize emin misiniz?\n\n" +
            "Ürün stok listesinden kaldırılacak ancak stok hareket geçmişi korunacaktır.",
            "Ürünü Pasifleştir",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        using var db = new StudioFlowDbContext();

        var dbProduct = db.Products.FirstOrDefault(p => p.Id == product.Id);

        if (dbProduct == null)
        {
            MessageBox.Show(
                "Ürün bulunamadı.",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return;
        }

        dbProduct.IsActive = false;
        dbProduct.UpdatedAt = DateTime.Now;

        db.SaveChanges();

        LoadProducts();
    }
    private void EditProductButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not Product product)
        {
            return;
        }

        var editWindow = new ProductEditWindow(product.Id)
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = editWindow.ShowDialog();

        if (result == true)
        {
            LoadProducts();
        }
    }
    private void StockHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not Product product)
        {
            return;
        }

        var historyWindow = new StockHistoryWindow(product.Id)
        {
            Owner = Window.GetWindow(this)
        };

        historyWindow.ShowDialog();
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }
    private void StockMovementButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not Product product)
        {
            return;
        }

        var movementWindow = new StockMovementWindow(product.Id)
        {
            Owner = Window.GetWindow(this)
        };

        movementWindow.ShowDialog();

        LoadProducts();
    }
    private void ApplyFilters()
    {
        using var db = new StudioFlowDbContext();

        var query = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

        string searchText = SearchTextBox?.Text?.Trim() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(p =>
                p.ProductName.Contains(searchText));
        }

        if (CategoryComboBox?.SelectedValue is int categoryId)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        ProductsDataGrid.ItemsSource = query
            .OrderBy(p => p.ProductName)
            .ToList();
    }
}