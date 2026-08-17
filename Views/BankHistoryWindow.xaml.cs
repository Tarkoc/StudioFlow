using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class BankHistoryWindow : Window
{
    private readonly int _bankAccountId;

    public BankHistoryWindow(int bankAccountId)
    {
        InitializeComponent();

        _bankAccountId = bankAccountId;

        LoadHistory();
    }

    private void LoadHistory()
    {
        using var db = new StudioFlowDbContext();

        var account = db.BankAccounts
            .FirstOrDefault(b => b.Id == _bankAccountId);

        if (account == null)
        {
            MessageBox.Show(
                "Banka hesabı bulunamadı.",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Close();
            return;
        }

        BankNameTextBlock.Text =
            $"{account.BankName} - {account.AccountName}";

        BalanceTextBlock.Text =
            $"Mevcut bakiye: ₺ {account.Balance:N2}";

        var movements = db.BankMovements
            .Where(m => m.BankAccountId == _bankAccountId)
            .OrderByDescending(m => m.Date)
            .Select(m => new
            {
                m.Date,

                MovementTypeDisplay =
                    m.MovementType == BankMovementType.Entry
                        ? "Para Girişi"
                        : "Para Çıkışı",

                AmountDisplay =
                    m.MovementType == BankMovementType.Entry
                        ? $"+ ₺ {m.Amount:N2}"
                        : $"- ₺ {m.Amount:N2}",

                m.Description
            })
            .ToList();

        MovementsDataGrid.ItemsSource = movements;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}