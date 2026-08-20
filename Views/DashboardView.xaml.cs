using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();

        LoadDashboard();
    }

    private void LoadDashboard()
    {
        using var db = new StudioFlowDbContext();

        // =========================
        // KASA
        // =========================

        var cashTransactions = db.CashTransactions
            .ToList();

        decimal totalIncome = cashTransactions
            .Where(t => t.TransactionType == CashTransactionType.Income)
            .Sum(t => t.Amount);

        decimal totalExpense = cashTransactions
            .Where(t => t.TransactionType == CashTransactionType.Expense)
            .Sum(t => t.Amount);

        decimal cashBalance = totalIncome - totalExpense;

        CashBalanceTextBlock.Text =
            $"₺ {cashBalance:N2}";


        // =========================
        // BANKA
        // =========================

        decimal bankBalance = db.BankAccounts
            .Where(b => b.IsActive)
            .Sum(b => b.Balance);

        BankBalanceTextBlock.Text =
            $"₺ {bankBalance:N2}";


        // =========================
        // KRİTİK STOK
        // =========================

        int criticalStockCount = db.Products
            .Count(p =>
                p.IsActive &&
                p.MinimumStock > 0 &&
                p.CurrentStock < p.MinimumStock);

        CriticalStockTextBlock.Text =
            $"{criticalStockCount} Ürün";


        // =========================
        // BUGÜNKÜ RANDEVULAR
        // =========================

        DateTime today = DateTime.Today;
        DateTime tomorrow = today.AddDays(1);

        var todayAppointments = db.Appointments
            .Where(a =>
                a.AppointmentDate >= today &&
                a.AppointmentDate < tomorrow &&
                a.Status != AppointmentStatus.Cancelled)
            .OrderBy(a => a.AppointmentDate)
            .Select(a => new
            {
                Time = a.AppointmentDate.ToString("HH:mm"),

                a.CustomerName,

                a.Service
            })
            .ToList();

        TodayAppointmentsItemsControl.ItemsSource =
            todayAppointments;

        // =========================
        // YAPILACAKLAR
        // =========================

        var pendingTodos = db.Todos
            .Where(t => !t.IsCompleted)
            .OrderBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .Take(5)
            .ToList();

        DashboardTodosItemsControl.ItemsSource = pendingTodos;


    }
}