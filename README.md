# Task Tracker

A small command-line task tracker built with **.NET** (no third-party NuGet packages). Tasks are stored in a **JSON file** on disk next to the executable.

## Requirements

- [.NET SDK 10](https://dotnet.microsoft.com/download) (target framework: `net10.0`)

## Build and run

From the project folder:

```bash
dotnet build
dotnet run -- <command> [arguments]
```

Or run the built executable:

```bash
dotnet build -c Release
./bin/Release/net10.0/TaskTracker.exe <command> [arguments]
```

On Windows (PowerShell):

```powershell
.\bin\Debug\net10.0\TaskTracker.exe list
```

Built-in help:

```bash
dotnet run -- --help
```

## Commands

| Command | Description |
|--------|-------------|
| `--help` | Show help |
| `add <description>` | Add a task (use quotes if the description contains spaces) |
| `update <task-id> <description>` | Change a task’s description |
| `delete <task-id>` | Remove a task |
| `mark-in-progress <task-id>` | Set status to **InProgress** |
| `mark-done <task-id>` | Set status to **Done** |
| `list` | List all tasks |
| `list todo` | List tasks with status **Todo** |
| `list in-progress` | List tasks with status **InProgress** |
| `list done` | List tasks with status **Done** |

### Examples

```bash
dotnet run -- add "Buy groceries"
dotnet run -- list
dotnet run -- mark-in-progress 1
dotnet run -- update 1 "Buy groceries and vegetables"
dotnet run -- mark-done 1
dotnet run -- list done
dotnet run -- delete 1
```

Task IDs are integers assigned when you add a task; IDs are not reused after delete.

## Data storage

- **Location:** `Data/todo-list.json` under the folder where the app runs (typically `bin/Debug/net10.0/Data/` or `bin/Release/net10.0/Data/`).
- **Format:** JSON with `Tasks` (array) and `NextTaskId` (number). Task `Status` values are stored as strings: `Todo`, `InProgress`, `Done`.
- The `Data/` folder is created on first run if it does not exist.

### Backup

Copy `Data/todo-list.json` to back up your tasks. To restore, place the file back in the same `Data` folder before running the app.

## Exit codes

| Code | Meaning |
|------|---------|
| `0` | Command completed without an unhandled exception |
| `1` | Unhandled error (for example file I/O or invalid JSON) |

Validation messages (bad arguments, task not found) are printed to the console; improving non-zero exits for those cases may be added later.

## Project layout

| File | Role |
|------|------|
| `Program.cs` | Entry point, exit code on failure |
| `CommandHandler.cs` | Parses and validates CLI commands |
| `TaskService.cs` | Add, update, delete, list |
| `Task.cs` / `FileData.cs` | Domain model and file root object |
| `FileService.cs` | Read/write `todo-list.json` |

Project URL: https://roadmap.sh/projects/task-tracker

