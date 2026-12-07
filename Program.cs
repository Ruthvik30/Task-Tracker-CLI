using Task_Tracker;
public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Action ExecutableCommand = new CommandHandler().Handle(args);
            FileService.EnsureFileExists();
            ExecutableCommand?.Invoke();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Environment.ExitCode = 1;
            return;
        }
        Environment.ExitCode = 0;
        return;
    }
}