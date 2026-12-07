namespace Task_Tracker
{
    public class CommandHandler
    {
        private int _taskId;
        public Action? Handle(string[] args)
        {
            if (!ValidateCommand(args)) return null;
            string command = args[0].ToLower();
            switch (command)
            {
                case "--help":
                    DisplayHelp();
                    return null;
                case "add":
                    return ValidateAddCommand(args)
                        ?.ValidateCommandDescription(args[1])
                        ?.BuildAction(() => TaskService.AddTask(args[1]));
                case "update":
                    return ValidateUpdateCommand(args)
                        ?.ValidateTaskId(args[1], "update")
                        ?.ValidateCommandDescription(args[2])
                        ?.BuildAction(() => TaskService.UpdateTask(taskId: _taskId, description: args[2]));
                case "delete":
                    return ValidateCommand(args, "delete")
                        ?.ValidateTaskId(args[1], "delete")
                        ?.BuildAction(() => TaskService.DeleteTask(taskId: _taskId));
                case "mark-in-progress":
                    return ValidateCommand(args, "mark-in-progress")
                        ?.ValidateTaskId(args[1], "mark-in-progress")
                        ?.BuildAction(() => TaskService.UpdateTask(taskId: _taskId, status: TaskStatus.InProgress));
                case "mark-done":
                    return ValidateCommand(args, "mark-done")
                        ?.ValidateTaskId(args[1], "mark-done")
                        ?.BuildAction(() => TaskService.UpdateTask(taskId: _taskId, status: TaskStatus.Done));
                case "list":
                    if (args.Length == 1)
                    {
                        return BuildAction(() => TaskService.ListTasks());
                    }
                    else if (args.Length == 2)
                    {
                        string filter = args[1].ToLower();
                        switch (filter)
                        {
                            case "done":
                                return BuildAction(() => TaskService.ListTasks(t => t.Status == TaskStatus.Done));
                            case "todo":
                                return BuildAction(() => TaskService.ListTasks(t => t.Status == TaskStatus.Todo));
                            case "in-progress":
                                return BuildAction(() => TaskService.ListTasks(t => t.Status == TaskStatus.InProgress));
                            default:
                                Console.WriteLine($"Unknown filter: {filter}");
                                Console.WriteLine("Available filters: done, todo, in-progress");
                                return null;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error: Too many arguments provided for 'list' command.");
                        Console.WriteLine("Usage: list [done|todo|in-progress]");
                    }
                    return null;
                default:
                    UnknownCommand(command);
                    return null;
            }
        }
        private bool ValidateCommand(string[] args)
        {
            if(args.Length == 0)
            {
                Console.WriteLine("No arguments provided. Please provide a command.");
                Console.WriteLine("Use '--help' to see available commands.");
                return false;
            }
            return true;
        }
        private CommandHandler? ValidateAddCommand(string[] args)
        {
            if(args.Length < 2)
            {
                Console.WriteLine("Error: Missing task description.");
                Console.WriteLine("Usage: add <description>");
                return null;
            }
            if(args.Length > 2)
            {
                Console.WriteLine("Error: Too many arguments provided for 'add' command.");
                Console.WriteLine("Usage: add <description>");
                Console.WriteLine("Note: If your task description contains spaces, enclose it in quotes.");
                return null;
            }
            return this;
        }
        private CommandHandler? ValidateUpdateCommand(string[] args)
        {
            if(args.Length < 3)
            {
                Console.WriteLine("Error: Missing task ID or description.");
                Console.WriteLine("Usage: update <task-id> <description>");
                return null;
            }
            if (args.Length > 3)
            {
                Console.WriteLine("Error: Too many arguments provided for 'update' command.");
                Console.WriteLine("Usage: update <task-id> <description>");
                Console.WriteLine("Note: If your task description contains spaces, enclose it in quotes.");
                return null;
            }
            return this;
        }
        private CommandHandler? ValidateTaskId(string taskId, string command)
        {
            if (!int.TryParse(taskId, out _taskId))
            {
                Console.WriteLine($"Error: Invalid task ID '{taskId}'. Task ID must be a valid integer.");
                return null;
            }
            return this;
        }
        private CommandHandler? ValidateCommandDescription(string description)
        {
            if(string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Error: Task description cannot be empty.");
                Console.WriteLine("Usage: add <description>");
                return null;
            }
            return this;
        }
        private CommandHandler? ValidateCommand(string[] args,string command)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Error: Missing task ID.");
                Console.WriteLine($"Usage: {command} <task-id>");
                return null;
            }
            if (args.Length > 2)
            {
                Console.WriteLine($"Error: Too many arguments provided for '{command}' command.");
                Console.WriteLine($"Usage: {command} <task-id>");
                return null;
            }
            return this;
        }
        private Action BuildAction(Action executeTask)
        {
            return executeTask;
        }
        private void DisplayHelp()
        {
            Console.WriteLine("==============================================================");
            Console.WriteLine("==============================================================");
            Console.WriteLine("===================Task Tracker Application===================");
            Console.WriteLine("==============================================================");
            Console.WriteLine("==============================================================");
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("Available commands:");
            Console.WriteLine("--help - Display this help message.");
            Console.WriteLine("add <description> - Add a new task. Use quotes for descriptions with spaces.");
            Console.WriteLine("update <task-id> <description> - Update an existing task. Use quotes for descriptions with spaces.");
            Console.WriteLine("delete <task-id> - Delete a task.");
            Console.WriteLine("mark-done <task-id> - Mark a task as done.");
            Console.WriteLine("mark-in-progress <task-id> - Mark a task as in progress.");
            Console.WriteLine("list - List all tasks.");
            Console.WriteLine("list done - List all tasks that are done.");
            Console.WriteLine("list todo - List all tasks that are not done.");
            Console.WriteLine("list in-progress - List all tasks that are in progress.");
            Console.WriteLine(Environment.NewLine);
            Console.WriteLine("==============================================================");
            Console.WriteLine("==============================================================");
        }
        private void UnknownCommand(string command)
        {
            Console.WriteLine($"Unknown command: {command}");
            Console.WriteLine("Use '--help' to see available commands.");
        }
    }
}
