using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class EmployeePaymentFormWindow : Window
{
    private readonly int _employeeId;

    public EmployeePaymentFormWindow(int employeeId)
    {
        InitializeComponent();

        _employeeId = employeeId;

        PaymentDatePicker.SelectedDate = DateTime.Today;
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void SaveButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        // TUTAR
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

        // TARİH
        if (PaymentDatePicker.SelectedDate == null)
        {
            MessageBox.Show(
                "Lütfen ödeme tarihini seçin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        using var db = new StudioFlowDbContext();

        var employee = db.Employees
            .FirstOrDefault(e => e.Id == _employeeId);

        if (employee == null)
        {
            MessageBox.Show(
                "Personel bulunamadı.",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return;
        }

        // ÖDEME TÜRÜ
        EmployeePaymentType paymentType =
            PaymentTypeComboBox.SelectedIndex switch
            {
                0 => EmployeePaymentType.Salary,
                1 => EmployeePaymentType.Advance,
                2 => EmployeePaymentType.Bonus,
                _ => EmployeePaymentType.Other
            };

        string paymentTypeText =
            paymentType switch
            {
                EmployeePaymentType.Salary => "Maaş",
                EmployeePaymentType.Advance => "Avans",
                EmployeePaymentType.Bonus => "Prim",
                _ => "Diğer"
            };

        string? description =
            string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim();

        // 1️⃣ PERSONEL ÖDEMESİ
        var payment = new EmployeePayment
        {
            EmployeeId = _employeeId,
            PaymentDate = PaymentDatePicker.SelectedDate.Value,
            Amount = amount,
            PaymentType = paymentType,
            Description = description
        };

        db.EmployeePayments.Add(payment);

        // 2️⃣ KASADAN GİDER
        var cashTransaction = new CashTransaction
        {
            TransactionType = CashTransactionType.Expense,

            Amount = amount,

            Category = "Personel Ödemesi",

            Description =
                $"{employee.FullName} - {paymentTypeText}" +
                (string.IsNullOrWhiteSpace(description)
                    ? ""
                    : $" - {description}"),

            Date = PaymentDatePicker.SelectedDate.Value,

            CreatedAt = DateTime.Now
        };

        db.CashTransactions.Add(cashTransaction);

        // İKİSİNİ BİRDEN KAYDET
        db.SaveChanges();

        MessageBox.Show(
            "Personel ödemesi kaydedildi ve kasa giderlerine işlendi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}