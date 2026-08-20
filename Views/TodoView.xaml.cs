using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class TodoView : UserControl
{
    public TodoView()
    {
        InitializeComponent();

        StatusComboBox.Items.Add("Tümü");
        StatusComboBox.Items.Add("Bekleyen");
        StatusComboBox.Items.Add("Tamamlandı");

        StatusComboBox.SelectedIndex = 0;

        LoadTodos();
    }

    private void LoadTodos()
    {
        using var db = new StudioFlowDbContext();

        var todos = db.Todos
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToList();

        TodosDataGrid.ItemsSource = todos;
    }

    private void ApplyFilters()
    {
        using var db = new StudioFlowDbContext();

        string search = SearchTextBox.Text.Trim();

        int status = StatusComboBox.SelectedIndex;

        var query = db.Todos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                t.Title.Contains(search) ||
                (t.Description != null &&
                 t.Description.Contains(search)));
        }

        if (status == 1)
        {
            query = query.Where(t => !t.IsCompleted);
        }
        else if (status == 2)
        {
            query = query.Where(t => t.IsCompleted);
        }

        var todos = query
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToList();

        TodosDataGrid.ItemsSource = todos;
    }

    private void AddTodoButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var window = new TodoWindow();

        if (window.ShowDialog() == true)
        {
            LoadTodos();
        }
    }

    private void EditTodoButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (TodosDataGrid.SelectedItem is not Todo todo)
        {
            MessageBox.Show(
                "Lütfen bir görev seçin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var window = new TodoWindow(todo.Id);

        if (window.ShowDialog() == true)
        {
            LoadTodos();
        }
    }

    private void CompleteTodoButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not Todo todo)
        {
            return;
        }

        using var db = new StudioFlowDbContext();

        var entity = db.Todos.FirstOrDefault(t => t.Id == todo.Id);

        if (entity == null)
            return;

        entity.IsCompleted = !entity.IsCompleted;

        db.SaveChanges();

        LoadTodos();
    }

    private void DeleteTodoButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.DataContext is not Todo todo)
        {
            return;
        }

        var result = MessageBox.Show(
            $"'{todo.Title}' görevini silmek istediğinize emin misiniz?",
            "Görev Sil",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        using var db = new StudioFlowDbContext();

        var entity = db.Todos.FirstOrDefault(t => t.Id == todo.Id);

        if (entity != null)
        {
            db.Todos.Remove(entity);
            db.SaveChanges();
        }

        LoadTodos();
    }

    private void SearchTextBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void StatusComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }
}