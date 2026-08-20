using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class AppointmentWindow : Window
{
    private readonly int? _appointmentId;

    public AppointmentWindow(int? appointmentId = null)
    {
        InitializeComponent();

        _appointmentId = appointmentId;

        AppointmentDatePicker.SelectedDate = DateTime.Today;

        if (_appointmentId.HasValue)
        {
            Title = "Randevuyu Düzenle";
            TitleTextBlock.Text = "Randevuyu Düzenle";

            LoadAppointment();
        }
    }

    private void LoadAppointment()
    {
        using var db = new StudioFlowDbContext();

        var appointment = db.Appointments
            .FirstOrDefault(a => a.Id == _appointmentId.Value);

        if (appointment == null)
        {
            MessageBox.Show(
                "Randevu bulunamadı.",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Close();
            return;
        }

        CustomerNameTextBox.Text = appointment.CustomerName;
        PhoneTextBox.Text = appointment.Phone ?? string.Empty;

        AppointmentDatePicker.SelectedDate =
            appointment.AppointmentDate.Date;

        TimeTextBox.Text =
            appointment.AppointmentDate.ToString("HH:mm");

        ServiceTextBox.Text = appointment.Service;

        StatusComboBox.SelectedIndex =
            appointment.Status switch
            {
                AppointmentStatus.Planned => 0,
                AppointmentStatus.Completed => 1,
                AppointmentStatus.Cancelled => 2,
                _ => 0
            };

        DescriptionTextBox.Text =
            appointment.Description ?? string.Empty;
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
        // Müşteri kontrolü
        if (string.IsNullOrWhiteSpace(CustomerNameTextBox.Text))
        {
            MessageBox.Show(
                "Müşteri adı zorunludur.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            CustomerNameTextBox.Focus();
            return;
        }

        // Hizmet kontrolü
        if (string.IsNullOrWhiteSpace(ServiceTextBox.Text))
        {
            MessageBox.Show(
                "Hizmet alanı zorunludur.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            ServiceTextBox.Focus();
            return;
        }

        // Tarih kontrolü
        if (AppointmentDatePicker.SelectedDate == null)
        {
            MessageBox.Show(
                "Lütfen tarih seçin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        // Saat kontrolü
        if (!TimeSpan.TryParse(
                TimeTextBox.Text,
                out TimeSpan time))
        {
            MessageBox.Show(
                "Saat geçerli değil. Örnek: 14:30",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            TimeTextBox.Focus();
            return;
        }

        DateTime appointmentDate =
            AppointmentDatePicker.SelectedDate.Value.Date
            .Add(time);

        AppointmentStatus status =
            StatusComboBox.SelectedIndex switch
            {
                1 => AppointmentStatus.Completed,
                2 => AppointmentStatus.Cancelled,
                _ => AppointmentStatus.Planned
            };

        using var db = new StudioFlowDbContext();

        if (_appointmentId.HasValue)
        {
            // DÜZENLE
            var appointment = db.Appointments
                .FirstOrDefault(a => a.Id == _appointmentId.Value);

            if (appointment == null)
            {
                MessageBox.Show(
                    "Randevu bulunamadı.",
                    "Hata",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            appointment.CustomerName =
                CustomerNameTextBox.Text.Trim();

            appointment.Phone =
                string.IsNullOrWhiteSpace(PhoneTextBox.Text)
                    ? null
                    : PhoneTextBox.Text.Trim();

            appointment.AppointmentDate =
                appointmentDate;

            appointment.Service =
                ServiceTextBox.Text.Trim();

            appointment.Status =
                status;

            appointment.Description =
                string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                    ? null
                    : DescriptionTextBox.Text.Trim();

            appointment.UpdatedAt = DateTime.Now;
        }
        else
        {
            // YENİ RANDEVU
            var appointment = new Appointment
            {
                CustomerName =
                    CustomerNameTextBox.Text.Trim(),

                Phone =
                    string.IsNullOrWhiteSpace(PhoneTextBox.Text)
                        ? null
                        : PhoneTextBox.Text.Trim(),

                AppointmentDate =
                    appointmentDate,

                Service =
                    ServiceTextBox.Text.Trim(),

                Status =
                    status,

                Description =
                    string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                        ? null
                        : DescriptionTextBox.Text.Trim(),

                CreatedAt = DateTime.Now,

                UpdatedAt = DateTime.Now
            };

            db.Appointments.Add(appointment);
        }
        var conflictingAppointment = db.Appointments
    .FirstOrDefault(a =>
        a.Id != (_appointmentId ?? 0) &&
        a.AppointmentDate == appointmentDate &&
        a.Status != AppointmentStatus.Cancelled);

        if (conflictingAppointment != null)
        {
            MessageBox.Show(
                $"Bu tarih ve saatte zaten bir randevu bulunuyor.\n\n" +
                $"Müşteri: {conflictingAppointment.CustomerName}\n" +
                $"Saat: {conflictingAppointment.AppointmentDate:HH:mm}",
                "Randevu Çakışması",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        db.SaveChanges();

        MessageBox.Show(
            _appointmentId.HasValue
                ? "Randevu başarıyla güncellendi."
                : "Randevu başarıyla kaydedildi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
    }
}