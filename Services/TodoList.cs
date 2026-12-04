using Session4TodoApp.Models;

namespace Session4TodoApp.Services;

public sealed class TodoList
{
    private readonly List<TodoItem> _items;
    private readonly TodoStorage _storage = new();
    private readonly bool _canSave;

    public string? LoadWarning { get; }
    public string? SaveWarning { get; private set; }

    public TodoList()
    {
        _canSave = _storage.TryLoad(out List<TodoItem> savedItems, out string? warning);
        _items = savedItems;
        LoadWarning = warning;
    }

    public bool Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return false;
        }

        _items.Add(new TodoItem(title.Trim()));
        Save();
        return true;
    }

    public bool Complete(int taskNumber)
    {
        if (taskNumber < 1 || taskNumber > _items.Count)
        {
            return false;
        }

        TodoItem item = _items[taskNumber - 1];

        if (item.IsDone)
        {
            return false;
        }

        item.MarkAsDone();
        Save();
        return true;
    }

    public void Show()
    {
        if (_items.Count == 0)
        {
            Console.WriteLine("No tasks yet. Add your first task!");
            return;
        }

        Console.WriteLine();
        for (int index = 0; index < _items.Count; index++)
        {
            TodoItem item = _items[index];
            string status = item.IsDone ? "x" : " ";
            Console.WriteLine($"{index + 1}. [{status}] {item.Title}");
        }
    }

    public void Save()
    {
        if (!_canSave)
        {
            SaveWarning = "Saving is disabled because the existing todo.json file could not be loaded. It was left unchanged to avoid overwriting your data.";
            return;
        }

        if (_storage.TrySave(_items, out string? errorMessage))
        {
            SaveWarning = null;
        }
        else
        {
            SaveWarning = errorMessage;
        }
    }
}
