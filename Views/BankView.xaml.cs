using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;

namespace StudioFlow.Views;

public partial class BankView : UserControl
{
    public BankView()
    {
        InitializeComponent();

        LoadBankAccounts();
    }

    private void LoadBankAccounts()
    {
        using var db = new StudioFlowDbContext();

        var accounts = db.BankAccounts
            .Where(b => b.IsActive)
            .OrderBy(b => b.BankName)
            .ThenBy(b => b.AccountName)
            .ToList();

        decimal totalBalance = accounts.Sum(b => b.Balance);

        TotalBalanceTextBlock.Text =
            $"₺ {totalBalance:N2}";

        BankAccountsDataGrid.ItemsSource = accounts;
    }

    private void AddBankButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Banka hesabı ekleme ekranını bir sonraki adımda oluşturacağız.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void BankMovementButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Banka hareketlerini bir sonraki adımda bağlayacağız.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void EditBankButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Banka düzenleme ekranını bir sonraki adımda oluşturacağız.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}