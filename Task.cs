
using System.Text.Json.Serialization;

namespace Task_Tracker
{
    public class Task
    {
        public int TaskId { get; set; }
        public string? Description { get; set; }
        public TaskStatus Status { set; get; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Task(int taskId, string description)
        {
            TaskId = taskId;
            Description = description;
            Status = TaskStatus.Todo;
            CreatedAt = DateTime.Now;
        }
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TaskStatus
    {
        Todo,
        InProgress,
        Done
    }
}
