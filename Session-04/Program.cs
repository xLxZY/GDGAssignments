using Session4TodoApp.Services;

var todoList = new TodoList();

Console.WriteLine("=== Session 4 To-Do App ===");

if (!string.IsNullOrWhiteSpace(todoList.LoadWarning))
{
    Console.WriteLine($"Warning: {todoList.LoadWarning}");
}

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("1. Show tasks");
    Console.WriteLine("2. Add a task");
    Console.WriteLine("3. Complete a task");
    Console.WriteLine("4. Save and exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine()?.Trim() ?? string.Empty;

    switch (choice)
    {
        case "1":
            todoList.Show();
            break;

        case "2":
            Console.Write("Enter the task title: ");
            string title = Console.ReadLine() ?? string.Empty;

            if (todoList.Add(title))
            {
                Console.WriteLine("Task added.");
                ShowSaveStatus(todoList);
            }
            else
            {
                Console.WriteLine("The task title cannot be empty.");
            }
            break;

        case "3":
            Console.Write("Enter the task number to complete: ");
            string taskNumberInput = Console.ReadLine() ?? string.Empty;

            if (int.TryParse(taskNumberInput, out int taskNumber) && todoList.Complete(taskNumber))
            {
                Console.WriteLine("Task marked as complete.");
                ShowSaveStatus(todoList);
            }
            else
            {
                Console.WriteLine("That task number is invalid or the task is already complete.");
            }
            break;

        case "4":
            todoList.Save();
            ShowSaveStatus(todoList);
            isRunning = false;
            break;

        default:
            Console.WriteLine("Please choose 1, 2, 3, or 4.");
            break;
    }
}

Console.WriteLine("Goodbye!");

static void ShowSaveStatus(TodoList todoList)
{
    if (string.IsNullOrWhiteSpace(todoList.SaveWarning))
    {
        Console.WriteLine("Changes saved to todo.json.");
    }
    else
    {
        Console.WriteLine($"Save warning: {todoList.SaveWarning}");
    }
}
