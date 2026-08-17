using System.Windows;
using StudioFlow.Views;

namespace StudioFlow;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        MainContent.Content = new DashboardView();
    }

    private void DashboardButton_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new DashboardView();
    }

    private void StockButton_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new StockView();
    }
    private void CashButton_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new CashView();
    }
    private void BankButton_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new BankView();
    }
}