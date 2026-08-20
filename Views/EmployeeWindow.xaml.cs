using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class EmployeeWindow : Window
{
    private readonly int? _employeeId;

    // YENİ PERSONEL
    public EmployeeWindow()
    {
        InitializeComponent();
    }

    // MEVCUT PERSONELİ DÜZENLE
    public EmployeeWindow(int employeeId)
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

        TitleTextBlock.Text = "Personel Düzenle";

        FullNameTextBox.Text = employee.FullName;
        PhoneTextBox.Text = employee.Phone;
        EmailTextBox.Text = employee.Email;
        PositionTextBox.Text = employee.Position;
        DescriptionTextBox.Text = employee.Description;
    }

    private void SaveButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
        {
            MessageBox.Show(
                "Ad Soyad alanı zorunludur.",
                "Eksik Bilgi",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            FullNameTextBox.Focus();

            return;
        }

        using var db = new StudioFlowDbContext();

        Employee employee;

        if (_employeeId.HasValue)
        {
            employee = db.Employees
                .FirstOrDefault(e => e.Id == _employeeId.Value);

            if (employee == null)
            {
                MessageBox.Show(
                    "Personel bulunamadı.",
                    "Hata",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }
        }
        else
        {
            employee = new Employee();

            db.Employees.Add(employee);
        }

        employee.FullName =
            FullNameTextBox.Text.Trim();

        employee.Phone =
            string.IsNullOrWhiteSpace(PhoneTextBox.Text)
                ? null
                : PhoneTextBox.Text.Trim();

        employee.Email =
            string.IsNullOrWhiteSpace(EmailTextBox.Text)
                ? null
                : EmailTextBox.Text.Trim();

        employee.Position =
            string.IsNullOrWhiteSpace(PositionTextBox.Text)
                ? null
                : PositionTextBox.Text.Trim();

        employee.Description =
            string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim();

        employee.UpdatedAt = DateTime.Now;

        db.SaveChanges();

        MessageBox.Show(
            _employeeId.HasValue
                ? "Personel başarıyla güncellendi."
                : "Personel başarıyla eklendi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
    }
}