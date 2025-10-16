namespace Home_Work_26_Files.Models
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string path = "greetings.txt";
            string errorLogPath = "error_log.txt";
            string logFilePath = "log.txt";
            string numberedFilePath = "output.txt";
            string countWordsFilePath = "word_counts.txt";
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();

            MyFilesClass MyFilesClass = new MyFilesClass();

            await MyFilesClass.WriteGreetingToFileAsync(path, name);
            await MyFilesClass.CounterLinesAsync(path);
            await MyFilesClass.ExtractErrorsAsync(path, errorLogPath);
            await MyFilesClass.NumberLineAsync(path, numberedFilePath);
            await MyFilesClass.LogProgramStartAsync(logFilePath);
            await MyFilesClass.CountWordsPerLineAsync(path, countWordsFilePath);
        }
    }
}
