using CetTodoApp.Data;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // a few sample items so the list is not empty when the app starts
        FakeDb.AddToDo("Test1", DateTime.Now.AddDays(-1));
        FakeDb.AddToDo("Test2", DateTime.Now.AddDays(1));
        FakeDb.AddToDo("Test3", DateTime.Now);

        RefreshListView();
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        var titleText = Title.Text?.Trim() ?? string.Empty;
        var dueDate = DueDate.Date;

        // simple validation for title
        if (string.IsNullOrWhiteSpace(titleText))
        {
            await DisplayAlert("Validation", "Please enter a title for the todo item.", "OK");
            return;
        }

        // simple validation for due date
        if (dueDate < DateTime.Today)
        {
            await DisplayAlert("Validation", "Due date cannot be in the past.", "OK");
            return;
        }

        FakeDb.AddToDo(titleText, dueDate);

        Title.Text = string.Empty;
        DueDate.Date = DateTime.Today;

        RefreshListView();
    }

    private void RefreshListView()
    {
        TasksListView.ItemsSource = null;

        TasksListView.ItemsSource = FakeDb.Data
            .Where(x => !x.IsComplete ||
                        (x.IsComplete && x.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
    }

    private void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        var item = e.SelectedItem as TodoItem;
        if (item == null)
        {
            return;
        }

        FakeDb.ChageCompletionStatus(item);
        RefreshListView();
    }
}
