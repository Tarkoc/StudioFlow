using System.Windows;
using Microsoft.EntityFrameworkCore;
using StudioFlow.Data;

namespace StudioFlow;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            using var db = new StudioFlowDbContext();

            // Veritabanı yoksa oluşturur,
            // varsa mevcut migration'ları uygular.
            db.Database.Migrate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Veritabanı başlatılırken bir hata oluştu.\n\n{ex.Message}",
                "StudioFlow - Veritabanı Hatası",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown();
        }
    }
}