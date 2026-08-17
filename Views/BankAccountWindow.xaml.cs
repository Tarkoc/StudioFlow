using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class BankAccountWindow : Window
{
    private readonly int? _bankAccountId;

    public BankAccountWindow(int? bankAccountId = null)
    {
        InitializeComponent();

        _bankAccountId = bankAccountId;

        if (_bankAccountId.HasValue)
        {
            Title = "Banka Hesabını Düzenle";
            LoadAccount();
        }
    }

    private void LoadAccount()
    {
        using var db = new StudioFlowDbContext();

        var account = db.BankAccounts
            .FirstOrDefault(b => b.Id == _bankAccountId.Value);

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

        BankNameTextBox.Text = account.BankName;
        AccountNameTextBox.Text = account.AccountName;
        IbanTextBox.Text = account.IBAN ?? string.Empty;
        BalanceTextBox.Text = account.Balance.ToString("0.##");
        DescriptionTextBox.Text = account.Description ?? string.Empty;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BankNameTextBox.Text))
        {
            MessageBox.Show(
                "Banka adı zorunludur.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            BankNameTextBox.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(AccountNameTextBox.Text))
        {
            MessageBox.Show(
                "Hesap adı zorunludur.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            AccountNameTextBox.Focus();
            return;
        }

        if (!decimal.TryParse(
                BalanceTextBox.Text,
                out decimal balance))
        {
            MessageBox.Show(
                "Bakiye geçerli bir sayı olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            BalanceTextBox.Focus();
            return;
        }

        using var db = new StudioFlowDbContext();

        if (_bankAccountId.HasValue)
        {
            // DÜZENLEME
            var account = db.BankAccounts
                .FirstOrDefault(b => b.Id == _bankAccountId.Value);

            if (account == null)
            {
                MessageBox.Show(
                    "Banka hesabı bulunamadı.",
                    "Hata",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            account.BankName = BankNameTextBox.Text.Trim();
            account.AccountName = AccountNameTextBox.Text.Trim();

            account.IBAN = string.IsNullOrWhiteSpace(IbanTextBox.Text)
                ? null
                : IbanTextBox.Text.Trim();

            account.Balance = balance;

            account.Description =
                string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                    ? null
                    : DescriptionTextBox.Text.Trim();

            account.UpdatedAt = DateTime.Now;
        }
        else
        {
            // YENİ HESAP
            var account = new BankAccount
            {
                BankName = BankNameTextBox.Text.Trim(),

                AccountName = AccountNameTextBox.Text.Trim(),

                IBAN = string.IsNullOrWhiteSpace(IbanTextBox.Text)
                    ? null
                    : IbanTextBox.Text.Trim(),

                Balance = balance,

                Description =
                    string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                        ? null
                        : DescriptionTextBox.Text.Trim(),

                IsActive = true,

                CreatedAt = DateTime.Now,

                UpdatedAt = DateTime.Now
            };

            db.BankAccounts.Add(account);
        }

        db.SaveChanges();

        MessageBox.Show(
            _bankAccountId.HasValue
                ? "Banka hesabı başarıyla güncellendi."
                : "Banka hesabı başarıyla eklendi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}