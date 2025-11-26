namespace CetTodoApp.Data;

public class TodoItem
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsComplete { get; set; }

    // simple helper that we can use in XAML triggers
    public bool IsOverdue => !IsComplete && DueDate.Date < DateTime.Now.Date;

    public TodoItem()
    {
        CreatedDate = DateTime.Now;
        IsComplete = false;
        Title = string.Empty;
    }
}
