using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class CashTransactionWindow : Window
{
    public CashTransactionWindow()
    {
        InitializeComponent();

        DatePicker.SelectedDate = DateTime.Today;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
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
            MessageBox.Show(
                "Kategori başarıyla eklendi. Kategori alanına elle yazabilirsiniz.",
                "StudioFlow",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // Tutar kontrolü
        if (!decimal.TryParse(
                AmountTextBox.Text,
                out decimal amount) ||
            amount <= 0)
        {
            MessageBox.Show(
                "Tutar 0'dan büyük bir değer olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            AmountTextBox.Focus();
            return;
        }

        // Kategori kontrolü
        string category = CategoryComboBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(category))
        {
            MessageBox.Show(
                "Kategori zorunludur.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            CategoryComboBox.Focus();
            return;
        }

        // Tarih kontrolü
        if (DatePicker.SelectedDate == null)
        {
            MessageBox.Show(
                "Lütfen bir tarih seçin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        // İşlem türü
        bool isIncome = TransactionTypeComboBox.SelectedIndex == 0;

        var transaction = new CashTransaction
        {
            TransactionType = isIncome
                ? CashTransactionType.Income
                : CashTransactionType.Expense,

            Amount = amount,

            Category = category,

            Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim(),

            Date = DatePicker.SelectedDate.Value,

            CreatedAt = DateTime.Now
        };

        using var db = new StudioFlowDbContext();

        db.CashTransactions.Add(transaction);

        db.SaveChanges();

        MessageBox.Show(
            "Kasa işlemi başarıyla kaydedildi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}