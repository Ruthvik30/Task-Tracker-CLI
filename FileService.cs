using System.Text;

namespace Task_Tracker
{
    public static class FileService
    {
        private static readonly string _fileName = "todo-list.json";
        private static readonly string _fileDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private static readonly string _filePath = Path.Combine(_fileDirectory, _fileName);
        public static void EnsureFileExists()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    return;
                }
                if (!Directory.Exists(_fileDirectory))
                {
                    Directory.CreateDirectory(_fileDirectory);
                }
                if (!File.Exists(_filePath))
                {
                    File.Create(_filePath).Dispose();
                }
            }
            catch (Exception)
            {
                throw; // Rethrow the exception to be handled by the caller
            }
        }
        public static void WriteToFile(string content)
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    throw new FileNotFoundException($"File '{_fileName}' does not exist at '{_fileDirectory}'.");
                }
                using FileStream stream = new FileStream(_filePath, FileMode.Open, FileAccess.Write, FileShare.None);
                using StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);
                writer.Write(content);
            }
            catch (UnauthorizedAccessException)
            {
                throw; // Rethrow the exception to be handled by the caller
            }
            catch (IOException)
            {
                throw; // Rethrow the exception to be handled by the caller
            }
            catch (Exception)
            {
                throw; // Rethrow the exception to be handled by the caller
            }
        }
        public static string ReadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    throw new FileNotFoundException($"File '{_fileName}' does not exist at '{_fileDirectory}'.");
                }
                return File.ReadAllText(_filePath, Encoding.UTF8);
            }
            catch (Exception)
            {
                throw; // Rethrow the exception to be handled by the caller
            }
        }
    }
}
