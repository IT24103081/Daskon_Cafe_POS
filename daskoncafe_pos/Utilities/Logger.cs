using System;
using System.IO;

namespace daskoncafe_pos.Utilities;

public class Logger
{
    private readonly string _logFilePath;

    public Logger(string logFileName = "app.log")
    {
        _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", logFileName);
        EnsureLogDirectoryExists();
    }

    public void LogInfo(string message) => Log("INFO", message);
    public void LogWarning(string message) => Log("WARNING", message);
    public void LogError(string message) => Log("ERROR", message);
    public void LogError(string message, Exception ex) => Log("ERROR", $"{message} - Exception: {ex.Message}");

    private void Log(string level, string message)
    {
        var logEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

        try
        {
            File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
        }
        catch
        {
            // Fallback to console if file logging fails
            Console.WriteLine(logEntry);
        }
    }

    private void EnsureLogDirectoryExists()
    {
        var logDir = Path.GetDirectoryName(_logFilePath);
        if (!Directory.Exists(logDir))
        {
            Directory.CreateDirectory(logDir!);
        }
    }
}
