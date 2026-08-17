using StudioFlow.Data;
using StudioFlow.Models;
using System.Windows;
using System.Windows.Controls;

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
        var bankWindow = new BankAccountWindow
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = bankWindow.ShowDialog();

        if (result == true)
        {
            LoadBankAccounts();
        }
    }

    private void BankMovementButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not BankAccount account)
        {
            return;
        }

        var movementWindow = new BankMovementWindow(account.Id)
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = movementWindow.ShowDialog();

        if (result == true)
        {
            LoadBankAccounts();
        }
    }
    private void BankHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not BankAccount account)
        {
            return;
        }

        var historyWindow = new BankHistoryWindow(account.Id)
        {
            Owner = Window.GetWindow(this)
        };

        historyWindow.ShowDialog();
    }

    private void EditBankButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not BankAccount account)
        {
            return;
        }

        var bankWindow = new BankAccountWindow(account.Id)
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = bankWindow.ShowDialog();

        if (result == true)
        {
            LoadBankAccounts();
        }
    }
}