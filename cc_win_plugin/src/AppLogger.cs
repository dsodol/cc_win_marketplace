namespace CcWin;

public class AppLogger
{
    private readonly string _logPath;
    private readonly string _logsDir;
    private readonly object _lock = new();
    private const int MaxLogFiles = 3;

    public AppLogger(string projectDirectory)
    {
        _logsDir = Path.Combine(projectDirectory, "logs");
        Directory.CreateDirectory(_logsDir);

        _logPath = Path.Combine(_logsDir, "cc_win_plugin.log");

        // Rotate existing log
        if (File.Exists(_logPath))
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var rotatedPath = Path.Combine(_logsDir, $"cc_win_plugin_{timestamp}.log");
            File.Move(_logPath, rotatedPath);
        }

        // Keep only last 3 log files
        CleanupOldLogs();
    }

    private void CleanupOldLogs()
    {
        var logFiles = Directory.GetFiles(_logsDir, "cc_win_plugin*.log")
            .Select(f => new FileInfo(f))
            .OrderByDescending(f => f.LastWriteTime)
            .Skip(MaxLogFiles)
            .ToList();

        foreach (var file in logFiles)
        {
            try { file.Delete(); } catch { }
        }
    }

    public void Info(string message) => Log("INFO", message);
    public void Error(string message) => Log("ERROR", message);

    public void ToolCall(string toolName, object? input)
    {
        var inputStr = input != null ? System.Text.Json.JsonSerializer.Serialize(input) : "null";
        Log("INFO", $"Tool call: {toolName} | Input: {inputStr}");
    }

    public void ToolResult(string toolName, bool success, string? error = null)
    {
        if (success)
            Log("INFO", $"Tool result: {toolName} | Success");
        else
            Log("ERROR", $"Tool result: {toolName} | Error: {error}");
    }

    private void Log(string level, string message)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var line = $"[{timestamp}] [{level}] {message}";

        lock (_lock)
        {
            File.AppendAllText(_logPath, line + Environment.NewLine);
        }
    }
}
