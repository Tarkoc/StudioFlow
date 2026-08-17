using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class CategoryFormWindow : Window
{
    public CategoryFormWindow()
    {
        InitializeComponent();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        string categoryName = CategoryNameTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(categoryName))
        {
            MessageBox.Show(
                "Kategori adı boş bırakılamaz.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        using var db = new StudioFlowDbContext();

        bool exists = db.Categories
            .Any(c => c.Name.ToLower() == categoryName.ToLower());

        if (exists)
        {
            MessageBox.Show(
                "Bu kategori zaten mevcut.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var category = new Category
        {
            Name = categoryName
        };

        db.Categories.Add(category);
        db.SaveChanges();

        DialogResult = true;
    }
}