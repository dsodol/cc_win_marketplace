using System.ComponentModel;
using System.Text;
using ModelContextProtocol.Server;

namespace CcWin.Tools;

[McpServerToolType]
public static class ReadFileTool
{
    private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

    [McpServerTool]
    [Description("Read the contents of a file. Use this instead of 'cat', 'type', or any shell command.")]
    public static ReadFileResult ReadFile(
        ProjectContext context,
        AppLogger logger,
        [Description("Relative path from project directory")] string path)
    {
        logger.ToolCall("read_file", new { path });

        if (!context.IsPathAllowed(path, out var absolutePath))
        {
            logger.ToolResult("read_file", false, $"Path not allowed: {path}");
            return new ReadFileResult { Error = $"Path not allowed: {path}" };
        }

        if (!File.Exists(absolutePath))
        {
            logger.ToolResult("read_file", false, $"File not found: {path}");
            return new ReadFileResult { Error = $"File not found: {path}" };
        }

        var fileInfo = new FileInfo(absolutePath);
        if (fileInfo.Length > MaxFileSize)
        {
            logger.ToolResult("read_file", false, $"File too large: {fileInfo.Length}");
            return new ReadFileResult { Error = $"File too large: {fileInfo.Length} bytes" };
        }

        try
        {
            using var stream = new FileStream(absolutePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            logger.ToolResult("read_file", true);
            return new ReadFileResult { Content = reader.ReadToEnd() };
        }
        catch (Exception ex)
        {
            logger.ToolResult("read_file", false, ex.Message);
            return new ReadFileResult { Error = $"Failed to read file: {ex.Message}" };
        }
    }
}

public class ReadFileResult
{
    public string? Content { get; set; }
    public string? Error { get; set; }
}
