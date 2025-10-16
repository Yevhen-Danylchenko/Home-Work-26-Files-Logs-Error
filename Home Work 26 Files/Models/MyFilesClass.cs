using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_Work_26_Files.Models
{
    internal class MyFilesClass
    {
        public async Task WriteGreetingToFileAsync(string path, string name)
        {
            using (StreamWriter writer = new StreamWriter(path, append: true))
            {
                await writer.WriteLineAsync($"Hello, {name}!");
            }

            using (StreamReader reader = new StreamReader(path))
            {
                string content = await reader.ReadToEndAsync();
                Console.WriteLine(content);
            }
        }

        public async Task CounterLinesAsync(string path)
        {
            int counter = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    counter++;
                }
            }
            Console.WriteLine($"Total lines: {counter}");
        }

        public async Task ExtractErrorsAsync(string inputPath, string outputPath)
        {
            List<string> errorLines = new List<string>();

            using (StreamReader reader = new StreamReader(inputPath))
            {
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (line.ToLower().Contains("error"))
                    {
                        errorLines.Add(line);
                    }
                }
            }

            using (StreamWriter writer = new StreamWriter(outputPath, append: false))
            {
                foreach (string errorLine in errorLines)
                {
                    await writer.WriteLineAsync(errorLine);
                }
            }

            Console.WriteLine($"Found and saved {errorLines.Count} error lines.");
        }

        public async Task NumberLineAsync(string path, string outputPath)
        {
            using (StreamReader reader = new StreamReader(path))
            using (StreamWriter writer = new StreamWriter(outputPath, append: false))
            {
                string line;
                int lineNumber = 1;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    await writer.WriteLineAsync($"{lineNumber}: {line}");
                    lineNumber++;
                }
            }
            Console.WriteLine($"Lines numbered and saved to {outputPath}.");
        }

        public async Task LogProgramStartAsync(string logFilePath)
        {
            string timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            string logEntry = $"[{timestamp}] Program started";

            using (StreamWriter writer = new StreamWriter(logFilePath, append: true))
            {
                await writer.WriteLineAsync(logEntry);
            }
        }

        public async Task CountWordsPerLineAsync(string inputPath, string outputPath)
        {
            List<string> results = new List<string>();

            using (StreamReader reader = new StreamReader(inputPath))
            {
                string line;
                int lineNumber = 1;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    int wordCount = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
                    results.Add($"Line {lineNumber}: {wordCount} words");
                    lineNumber++;
                }
            }

            using (StreamWriter writer = new StreamWriter(outputPath, append: false))
            {
                foreach (string result in results)
                {
                    await writer.WriteLineAsync(result);
                }
            }

            Console.WriteLine($"Processed {results.Count} lines. Results saved to file: {outputPath}");
        }
    }
}
