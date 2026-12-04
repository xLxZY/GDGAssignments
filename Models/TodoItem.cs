using System.Text.Json.Serialization;

namespace Session4TodoApp.Models;

public sealed class TodoItem
{
    public string Title { get; private set; }
    public bool IsDone { get; private set; }

    public TodoItem(string title)
    {
        Title = title;
        IsDone = false;
    }

    // System.Text.Json uses this constructor when it loads saved tasks.
    [JsonConstructor]
    public TodoItem(string title, bool isDone)
    {
        Title = title;
        IsDone = isDone;
    }

    public void MarkAsDone()
    {
        IsDone = true;
    }
}
