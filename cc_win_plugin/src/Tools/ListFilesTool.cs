using System.ComponentModel;
using ModelContextProtocol.Server;

namespace CcWin.Tools;

[McpServerToolType]
public static class ListFilesTool
{
    [McpServerTool]
    [Description("List files and directories at a path. Use this instead of 'dir', 'ls', or any shell command. Returns name, type (file/directory), size, and modification time.")]
    public static ListFilesResult ListFiles(
        ProjectContext context,
        AppLogger logger,
        [Description("Relative path from project directory. Use '.' for project root.")] string path)
    {
        logger.ToolCall("list_files", new { path });

        if (!context.IsPathAllowed(path, out var absolutePath))
        {
            logger.ToolResult("list_files", false, $"Path not allowed: {path}");
            return new ListFilesResult { Error = $"Path not allowed: {path}" };
        }

        if (!Directory.Exists(absolutePath))
        {
            logger.ToolResult("list_files", false, $"Path not found: {path}");
            return new ListFilesResult { Error = $"Path not found: {path}" };
        }

        var entries = new List<FileEntry>();

        foreach (var dir in Directory.GetDirectories(absolutePath).OrderBy(d => d))
        {
            var info = new DirectoryInfo(dir);
            entries.Add(new FileEntry
            {
                Name = info.Name,
                Type = "directory",
                Size = 0,
                Modified = info.LastWriteTimeUtc.ToString("o")
            });
        }

        foreach (var file in Directory.GetFiles(absolutePath).OrderBy(f => f))
        {
            var info = new FileInfo(file);
            entries.Add(new FileEntry
            {
                Name = info.Name,
                Type = "file",
                Size = info.Length,
                Modified = info.LastWriteTimeUtc.ToString("o")
            });
        }

        logger.ToolResult("list_files", true);
        return new ListFilesResult { Files = entries };
    }
}

public class ListFilesResult
{
    public List<FileEntry>? Files { get; set; }
    public string? Error { get; set; }
}

public class FileEntry
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public long Size { get; set; }
    public string Modified { get; set; } = "";
}
