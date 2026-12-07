using System.Text.Json;

namespace Task_Tracker
{
    public static class TaskService
    {
        public static void AddTask(string description)
        {
            var fileData = GetFileDataObject();
            Task task = new Task(fileData.NextTaskId, description);
            fileData.Tasks.Add(task);
            fileData.NextTaskId++;
            FileService.WriteToFile(JsonSerializer.Serialize(fileData));
            Console.WriteLine($"Task added successfully (ID: {task.TaskId})");
        }
        public static void UpdateTask(int taskId, string? description = null, TaskStatus? status = null)
        {
            var fileData = GetFileDataObject();
            var task = fileData.Tasks.FirstOrDefault(t => t.TaskId == taskId);
            if (task == null)
            {
                Console.WriteLine($"Task with ID {taskId} not found.");
                Environment.ExitCode = 1;
                return;
            }
            if (description != null)
            {
                task.Description = description;
            }
            if (status != null)
            {
                task.Status = status.Value;
            }
            task.UpdatedAt = DateTime.Now;
            FileService.WriteToFile(JsonSerializer.Serialize(fileData));
            Console.WriteLine($"Task updated successfully (ID: {task.TaskId})");
        }
        public static void DeleteTask(int taskId)
        {
            var fileData = GetFileDataObject();
            var task = fileData.Tasks.FirstOrDefault(t => t.TaskId == taskId);
            if (task == null)
            {
                Console.WriteLine($"Task with ID {taskId} not found.");
                Environment.ExitCode = 1;
                return;
            }
            fileData.Tasks.Remove(task);
            FileService.WriteToFile(JsonSerializer.Serialize(fileData));
            Console.WriteLine($"Task deleted successfully (ID: {task.TaskId})");
        }
        public static void ListTasks(Func<Task, bool>? filters = null)
        {
            var fileData = GetFileDataObject();
            var tasks = filters == null ? fileData.Tasks : fileData.Tasks.Where(filters).ToList();
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }
            Console.WriteLine("Tasks:");
            foreach (var task in tasks)
            {
                Console.WriteLine($"ID: {task.TaskId}, Description: {task.Description}, Status: {task.Status}, Created At: {task.CreatedAt}, Updated At: {task.UpdatedAt}");
            }
        }
        private static FileData GetFileDataObject()
        {
            string fileContent = FileService.ReadFromFile();
            return string.IsNullOrEmpty(fileContent) ? new FileData() : JsonSerializer.Deserialize<FileData>(fileContent) ?? new FileData();
        }
    }
}
