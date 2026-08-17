using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class CashView : UserControl
{
    public CashView()
    {
        InitializeComponent();

        LoadTransactions();
    }

    private void LoadTransactions()
    {
        using var db = new StudioFlowDbContext();

        var transactions = db.CashTransactions
            .OrderByDescending(t => t.Date)
            .ToList();

        decimal totalIncome = transactions
            .Where(t => t.TransactionType == CashTransactionType.Income)
            .Sum(t => t.Amount);

        decimal totalExpense = transactions
            .Where(t => t.TransactionType == CashTransactionType.Expense)
            .Sum(t => t.Amount);

        decimal balance = totalIncome - totalExpense;

        BalanceTextBlock.Text =
            $"₺ {balance:N2}";

        TotalIncomeTextBlock.Text =
            $"₺ {totalIncome:N2}";

        TotalExpenseTextBlock.Text =
            $"₺ {totalExpense:N2}";

        var displayTransactions = transactions
            .Select(t => new
            {
                t.Date,

                TransactionTypeDisplay =
                    t.TransactionType == CashTransactionType.Income
                        ? "Gelir"
                        : "Gider",

                t.Category,
                t.Amount,
                t.Description
            })
            .ToList();

        CashTransactionsDataGrid.ItemsSource = displayTransactions;
    }

    private void AddTransactionButton_Click(object sender, RoutedEventArgs e)
    {
        var transactionWindow = new CashTransactionWindow
        {
            Owner = Window.GetWindow(this)
        };

        bool? result = transactionWindow.ShowDialog();

        if (result == true)
        {
            LoadTransactions();
        }
    }
}