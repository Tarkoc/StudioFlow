using System.Linq;
using System.Windows;
using StudioFlow.Data;
using StudioFlow.Models;

namespace StudioFlow.Views;

public partial class TodoWindow : Window
{
    private readonly int? _todoId;

    public TodoWindow(int? todoId = null)
    {
        InitializeComponent();

        _todoId = todoId;

        if (_todoId.HasValue)
        {
            TitleTextBlock.Text = "Görevi Düzenle";
            LoadTodo();
        }
    }

    private void LoadTodo()
    {
        using var db = new StudioFlowDbContext();

        var todo = db.Todos
            .FirstOrDefault(t => t.Id == _todoId.Value);

        if (todo == null)
            return;

        TitleTextBox.Text = todo.Title;
        DescriptionTextBox.Text = todo.Description;

        if (todo.DueDate.HasValue)
        {
            DueDatePicker.SelectedDate = todo.DueDate.Value;
        }
    }

    private void SaveButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show(
                "Görev başlığı boş bırakılamaz.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        using var db = new StudioFlowDbContext();

        Todo todo;

        if (_todoId.HasValue)
        {
            todo = db.Todos
                .FirstOrDefault(t => t.Id == _todoId.Value);

            if (todo == null)
            {
                MessageBox.Show(
                    "Görev bulunamadı.",
                    "Hata",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }
        }
        else
        {
            todo = new Todo();

            db.Todos.Add(todo);
        }

        todo.Title = TitleTextBox.Text.Trim();

        todo.Description =
            string.IsNullOrWhiteSpace(DescriptionTextBox.Text)
                ? null
                : DescriptionTextBox.Text.Trim();

        todo.DueDate = DueDatePicker.SelectedDate;

        db.SaveChanges();

        MessageBox.Show(
            _todoId.HasValue
                ? "Görev başarıyla güncellendi."
                : "Görev başarıyla eklendi.",
            "Başarılı",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}