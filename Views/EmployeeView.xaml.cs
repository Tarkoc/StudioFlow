using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;

namespace StudioFlow.Views;

public partial class EmployeeView : UserControl
{
    public EmployeeView()
    {
        InitializeComponent();

        StatusComboBox.SelectedIndex = 0;

        LoadEmployees();
    }

    private void LoadEmployees()
    {
        using var db = new StudioFlowDbContext();

        var employees = db.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new
            {
                e.Id,
                e.FullName,
                e.Phone,
                e.Email,
                e.Position,
                e.IsActive,

                StatusText = e.IsActive
                    ? "Aktif"
                    : "Pasif",

                ActionText = e.IsActive
                    ? "Pasifleştir"
                    : "Aktifleştir"
            })
            .ToList();

        string searchText =
            SearchTextBox?.Text?.Trim() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            employees = employees
                .Where(e =>
                    e.FullName.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (e.Phone != null &&
                     e.Phone.Contains(
                         searchText,
                         StringComparison.OrdinalIgnoreCase))
                    ||
                    (e.Position != null &&
                     e.Position.Contains(
                         searchText,
                         StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        if (StatusComboBox?.SelectedIndex == 1)
        {
            employees = employees
                .Where(e => e.IsActive)
                .ToList();
        }
        else if (StatusComboBox?.SelectedIndex == 2)
        {
            employees = employees
                .Where(e => !e.IsActive)
                .ToList();
        }

        EmployeesDataGrid.ItemsSource = employees;
    }

    private void AddEmployeeButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var window = new EmployeeWindow
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = window.ShowDialog();

        if (result == true)
        {
            LoadEmployees();
        }
    }

    private void EditEmployeeButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext == null)
        {
            return;
        }

        dynamic employee = button.DataContext;

        var window = new EmployeeWindow((int)employee.Id)
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = window.ShowDialog();

        if (result == true)
        {
            LoadEmployees();
        }
    }

    private void ToggleEmployeeStatusButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext == null)
        {
            return;
        }

        dynamic employee = button.DataContext;

        int employeeId = (int)employee.Id;

        using var db = new StudioFlowDbContext();

        var existingEmployee = db.Employees
            .FirstOrDefault(e => e.Id == employeeId);

        if (existingEmployee == null)
        {
            return;
        }

        existingEmployee.IsActive =
            !existingEmployee.IsActive;

        existingEmployee.UpdatedAt =
            DateTime.Now;

        db.SaveChanges();

        LoadEmployees();
    }

    private void SearchTextBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        LoadEmployees();
    }

    private void StatusComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (!IsInitialized)
        {
            return;
        }

        LoadEmployees();
    }
    private void EmployeePaymentsButton_Click(
    object sender,
    RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext == null)
        {
            return;
        }

        dynamic employee = button.DataContext;

        int employeeId = (int)employee.Id;

        var window = new EmployeePaymentsWindow(employeeId)
        {
            Owner = Window.GetWindow(this)
        };

        window.ShowDialog();
    }
}