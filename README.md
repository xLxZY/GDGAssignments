&#x20;Programming Assignments and tasks For GDG

<<<<<<< HEAD
A small C# console todo application  using OOP and saves tasks in a JSON file so they remain available after the app closes.

## Features

- Add a task.
- Display all tasks and their completion status.
- Mark a task as complete.
- Automatically save changes to `todo.json`.
- Load saved tasks when the application starts.
- Handle common JSON and file access errors without unexpectedly crashing.

## Menu

1. **Show tasks** - displays  saved tasks
2. **Add a task** - creates a task & you enter the title
3. **Complete a task** - marks a task as done by its displayed number
4. **Save and exit** - saves the current list and closes the app

<img width="621" height="242" alt="image" src="https://github.com/user-attachments/assets/730ec2cc-690f-42e1-8430-fbef403ea2a1" />

Changes are saved after adding or completing a task the data file named `todo.json` 

## Project structure

```text
TodoApp/
├── Models/
│   └── TodoItem.cs
├── Services/
│   ├── TodoList.cs
│   └── TodoStorage.cs
├── Program.cs
├── TodoApp.csproj
├── .gitignore
└── README.md
```

## OOP concepts used

- **class and object:** `TodoItem` defines a task each task added is an object
- **wncapsulation:** the task list is private inside `TodoList` and a task's completion state is changed through `MarkAsDone()`
- **separation of responsibilities:** `TodoList` manages tasks while `TodoStorage` handles JSON file operations

## Data format

tasks are stored as readable JSON. For example:

```json
[
  {
    "Title": "Study C#",
    "IsDone": false
  }
]
```

## Error handling

the file operations in `TodoStorage` use `try` /`catch` to handle invalid JSON file access and  problems and permission errors If an existing JSON file cannot be loaded the app leaves it unchanged and disables saving for that session to avoid overwriting the original data.

<img width="571" height="1079" alt="image" src="https://github.com/user-attachments/assets/6c4cc728-aa3a-48c6-9614-41c35fa202f8" />

<img width="356" height="307" alt="image" src="https://github.com/user-attachments/assets/336bc374-188c-4658-a3ea-05dbf803bdeb" />
=======
>>>>>>> 34040f4 (Organize repository by sessions)
