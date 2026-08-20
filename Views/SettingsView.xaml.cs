using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();

        LoadSettings();
    }

    private void LoadSettings()
    {
        using var db = new StudioFlowDbContext();

        var settings = db.Settings.FirstOrDefault();

        // Daha önce ayar kaydedilmemişse varsayılan ayar oluştur
        if (settings == null)
        {
            settings = new Settings();

            db.Settings.Add(settings);
            db.SaveChanges();
        }

        // Veritabanındaki bilgileri forma getir
        StudioNameTextBox.Text =
            settings.StudioName;

        PhoneTextBox.Text =
            settings.Phone ?? string.Empty;

        EmailTextBox.Text =
            settings.Email ?? string.Empty;

        AddressTextBox.Text =
            settings.Address ?? string.Empty;

        TaxRateTextBox.Text =
            settings.TaxRate.ToString();

        // Para birimini seç
        foreach (ComboBoxItem item in CurrencyComboBox.Items)
        {
            if (item.Tag?.ToString() == settings.Currency)
            {
                CurrencyComboBox.SelectedItem = item;
                break;
            }
        }
    }

    private void SaveSettingsButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        // =========================
        // STÜDYO ADI KONTROLÜ
        // =========================

        if (string.IsNullOrWhiteSpace(StudioNameTextBox.Text))
        {
            MessageBox.Show(
                "Stüdyo adı boş bırakılamaz.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            StudioNameTextBox.Focus();

            return;
        }


        // =========================
        // KDV KONTROLÜ
        // =========================

        if (!decimal.TryParse(
                TaxRateTextBox.Text,
                out decimal taxRate))
        {
            MessageBox.Show(
                "KDV oranı geçerli bir sayı olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            TaxRateTextBox.Focus();

            return;
        }

        if (taxRate < 0 || taxRate > 100)
        {
            MessageBox.Show(
                "KDV oranı 0 ile 100 arasında olmalıdır.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            TaxRateTextBox.Focus();

            return;
        }


        // =========================
        // VERİTABANI
        // =========================

        using var db = new StudioFlowDbContext();

        var settings = db.Settings.FirstOrDefault();


        // Daha önce kayıt yoksa oluştur
        if (settings == null)
        {
            settings = new Settings();

            db.Settings.Add(settings);
        }


        // =========================
        // FORM VERİLERİNİ AKTAR
        // =========================

        settings.StudioName =
            StudioNameTextBox.Text.Trim();

        settings.Phone =
            string.IsNullOrWhiteSpace(PhoneTextBox.Text)
                ? null
                : PhoneTextBox.Text.Trim();

        settings.Email =
            string.IsNullOrWhiteSpace(EmailTextBox.Text)
                ? null
                : EmailTextBox.Text.Trim();

        settings.Address =
            string.IsNullOrWhiteSpace(AddressTextBox.Text)
                ? null
                : AddressTextBox.Text.Trim();

        settings.TaxRate =
            taxRate;


        // =========================
        // PARA BİRİMİ
        // =========================

        if (CurrencyComboBox.SelectedItem is ComboBoxItem selectedCurrency)
        {
            settings.Currency =
                selectedCurrency.Tag?.ToString() ?? "₺";
        }


        // =========================
        // GÜNCELLEME TARİHİ
        // =========================

        settings.UpdatedAt =
            DateTime.Now;


        // =========================
        // KAYDET
        // =========================

        db.SaveChanges();


        // =========================
        // BAŞARILI MESAJ
        // =========================

        MessageBox.Show(
            "Ayarlar başarıyla kaydedildi.",
            "StudioFlow",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}