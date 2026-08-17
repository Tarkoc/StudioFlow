using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class BankMovementWindow : Window
{
    private readonly int _bankAccountId;

    public BankMovementWindow(int bankAccountId)
    {
        InitializeComponent();

        _bankAccountId = bankAccountId;

        DatePicker.SelectedDate = DateTime.Today;

        LoadBankAccount();
    }

    private void LoadBankAccount()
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
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(
                AmountTextBox.Text,
                out decimal amount) ||
            amount <= 0)
        {
            MessageBox.Show(
                "Tutar 0'dan büyük olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            AmountTextBox.Focus();
            return;
        }

        if (DatePicker.SelectedDate == null)
        {
            MessageBox.Show(
                "Lütfen bir tarih seçin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        bool isEntry = MovementTypeComboBox.SelectedIndex == 0;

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

            return;
        }

        // Para çıkışında mevcut bakiyeden fazla çıkış yapılmasını engelle
        if (!isEntry && amount > account.Balance)
        {
            MessageBox.Show(
                $"Yetersiz bakiye!\n\n" +
                $"Mevcut bakiye: ₺ {account.Balance:N2}\n" +
                $"Çıkış tutarı: ₺ {amount:N2}",
                "Bakiye Yetersiz",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        // Banka bakiyesini güncelle
        if (isEntry)
        {
            account.Balance += amount;
        }
        else
        {
            account.Balance -= amount;
        }

        account.UpdatedAt = DateTime.Now;

        // Hareket oluştur
        var movement = new BankMovement
        {
            BankAccountId = account.Id,

            MovementType = isEntry
                ? BankMovementType.Entry
                : BankMovementType.Exit,

            Amount = amount,

            Description = string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim(),

            Date = DatePicker.SelectedDate.Value,

            CreatedAt = DateTime.Now
        };

        db.BankMovements.Add(movement);

        db.SaveChanges();

        MessageBox.Show(
            "Banka işlemi başarıyla kaydedildi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}