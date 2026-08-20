using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class CalendarView : UserControl
{
    public CalendarView()
    {
        InitializeComponent();

        SelectedDatePicker.SelectedDate = DateTime.Today;

        LoadAppointments();
    }

    private void LoadAppointments()
    {
        if (SelectedDatePicker.SelectedDate == null)
        {
            return;
        }

        DateTime selectedDate = SelectedDatePicker.SelectedDate.Value.Date;
        DateTime nextDate = selectedDate.AddDays(1);

        using var db = new StudioFlowDbContext();

        var appointments = db.Appointments
            .Where(a =>
                a.AppointmentDate >= selectedDate &&
                a.AppointmentDate < nextDate)
            .OrderBy(a => a.AppointmentDate)
            .Select(a => new
            {
                a.Id,
                a.AppointmentDate,
                a.CustomerName,
                a.Phone,
                a.Service,

                StatusDisplay =
                    a.Status == AppointmentStatus.Planned
                        ? "Planlı"
                        : a.Status == AppointmentStatus.Completed
                            ? "Tamamlandı"
                            : "İptal"
            })
            .ToList();

        AppointmentsDataGrid.ItemsSource = appointments;
    }

    private void SelectedDatePicker_SelectedDateChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        LoadAppointments();
    }

    private void AddAppointmentButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var appointmentWindow = new AppointmentWindow
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = appointmentWindow.ShowDialog();

        if (result == true)
        {
            LoadAppointments();
        }
    }

    private void EditAppointmentButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext == null)
        {
            return;
        }

        dynamic appointment = button.DataContext;

        var appointmentWindow =
            new AppointmentWindow((int)appointment.Id)
            {
                Owner = Window.GetWindow(this)
            };

        bool? result = appointmentWindow.ShowDialog();

        if (result == true)
        {
            LoadAppointments();
        }
    }
}