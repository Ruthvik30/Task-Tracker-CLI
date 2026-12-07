
namespace Task_Tracker
{
    public class FileData
    {
        public List<Task> Tasks { get; set; } = new List<Task>();
        public int NextTaskId { get; set; } = 1;
    }
}
