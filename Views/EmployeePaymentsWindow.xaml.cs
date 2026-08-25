using System.Windows;
using StudioFlow.Data;

namespace StudioFlow.Views;

public partial class EmployeePaymentsWindow : Window
{
    private readonly int _employeeId;

    public EmployeePaymentsWindow(int employeeId)
    {
        InitializeComponent();

        _employeeId = employeeId;

        LoadEmployee();
    }

    private void LoadEmployee()
    {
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

            Close();

            return;
        }

        EmployeeNameTextBlock.Text =
            $"{employee.FullName} - Ödeme Geçmişi";

        LoadPayments();
    }

    private void LoadPayments()
    {
        using var db = new StudioFlowDbContext();

        var payments = db.EmployeePayments
            .Where(p => p.EmployeeId == _employeeId)
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => new
            {
                p.Id,
                p.PaymentDate,
                p.Amount,
                p.Description,

                PaymentTypeText =
                    p.PaymentType == Models.EmployeePaymentType.Salary
                        ? "Maaş"
                        : p.PaymentType == Models.EmployeePaymentType.Advance
                            ? "Avans"
                            : p.PaymentType == Models.EmployeePaymentType.Bonus
                                ? "Prim"
                                : "Diğer"
            })
            .ToList();

        PaymentsDataGrid.ItemsSource = payments;

        decimal totalPayment = payments.Sum(p => p.Amount);

        decimal salaryPayment = payments
            .Where(p =>
                p.PaymentTypeText == "Maaş")
            .Sum(p => p.Amount);

        decimal advancePayment = payments
            .Where(p =>
                p.PaymentTypeText == "Avans")
            .Sum(p => p.Amount);

        TotalPaymentTextBlock.Text =
            $"{totalPayment:N2} ₺";

        SalaryPaymentTextBlock.Text =
            $"{salaryPayment:N2} ₺";

        AdvancePaymentTextBlock.Text =
            $"{advancePayment:N2} ₺";
    }

    private void AddPaymentButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        var window = new EmployeePaymentFormWindow(_employeeId)
        {
            Owner = this
        };

        bool? result = window.ShowDialog();

        if (result == true)
        {
            LoadPayments();
        }
    }
}