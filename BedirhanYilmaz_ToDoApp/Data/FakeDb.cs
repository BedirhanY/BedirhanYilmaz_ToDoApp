using System.IO;
using SQLite;
using Microsoft.Maui.Storage;

namespace CetTodoApp.Data;

public static class FakeDb
{
    private static readonly SQLiteConnection _db;

    static FakeDb()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "todos.db3");
        _db = new SQLiteConnection(dbPath);
        _db.CreateTable<TodoItem>();
    }

    public static List<TodoItem> Data => _db.Table<TodoItem>().ToList();

    public static void AddToDo(TodoItem item)
    {
        if (item == null)
        {
            return;
        }

        _db.Insert(item);
    }

    public static void AddToDo(string title, DateTime dueDate)
    {
        var item = new TodoItem
        {
            Title = title,
            DueDate = dueDate
        };

        _db.Insert(item);
    }

    public static void ChageCompletionStatus(TodoItem item)
    {
        if (item == null)
        {
            return;
        }

        item.IsComplete = !item.IsComplete;
        _db.Update(item);
    }
}
