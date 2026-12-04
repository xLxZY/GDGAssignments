using System.Text.Json;
using Session4TodoApp.Models;

namespace Session4TodoApp.Services;

internal sealed class TodoStorage
{
    private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "todo.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public bool TryLoad(out List<TodoItem> items, out string? errorMessage)
    {
        items = new List<TodoItem>();
        errorMessage = null;

        try
        {
            if (!File.Exists(_filePath))
            {
                return true;
            }

            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return true;
            }

            items = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions)
                    ?? new List<TodoItem>();

            return true;
        }
        catch (JsonException exception)
        {
            errorMessage = $"todo.json contains invalid JSON. The existing file was left unchanged. Details: {exception.Message}";
            return false;
        }
        catch (IOException exception)
        {
            errorMessage = $"The saved tasks could not be read. Details: {exception.Message}";
            return false;
        }
        catch (UnauthorizedAccessException exception)
        {
            errorMessage = $"Permission was denied while reading todo.json. Details: {exception.Message}";
            return false;
        }
    }

    public bool TrySave(IEnumerable<TodoItem> items, out string? errorMessage)
    {
        errorMessage = null;

        try
        {
            string json = JsonSerializer.Serialize(items, JsonOptions);
            File.WriteAllText(_filePath, json);
            return true;
        }
        catch (JsonException exception)
        {
            errorMessage = $"The tasks could not be converted to JSON. Details: {exception.Message}";
            return false;
        }
        catch (IOException exception)
        {
            errorMessage = $"todo.json could not be written. Details: {exception.Message}";
            return false;
        }
        catch (UnauthorizedAccessException exception)
        {
            errorMessage = $"Permission was denied while saving todo.json. Details: {exception.Message}";
            return false;
        }
    }
}
