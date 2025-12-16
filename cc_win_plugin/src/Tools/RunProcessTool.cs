using System.ComponentModel;
using System.Diagnostics;
using ModelContextProtocol.Server;

namespace CcWin.Tools;

[McpServerToolType]
public static class RunProcessTool
{
    [McpServerTool]
    [Description("Start a process and return its PID. Use this instead of shell commands. Working directory is always the project root.")]
    public static RunProcessResult RunProcess(
        ProjectContext context,
        ProcessTracker tracker,
        AppLogger logger,
        [Description("Executable name or path")] string command,
        [Description("Command line arguments")] string[]? args = null)
    {
        logger.ToolCall("run_process", new { command, args });

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = command,
                WorkingDirectory = context.ProjectDirectory,
                UseShellExecute = false,
                CreateNoWindow = false
            };

            if (args != null)
            {
                foreach (var arg in args)
                    startInfo.ArgumentList.Add(arg);
            }

            var process = Process.Start(startInfo);
            if (process == null)
            {
                logger.ToolResult("run_process", false, $"Failed to start: {command}");
                return new RunProcessResult { Error = $"Failed to start process: {command}" };
            }

            tracker.Track(process.Id);
            logger.Info($"Process started: PID={process.Id}, Command={command}");
            logger.ToolResult("run_process", true);
            return new RunProcessResult { Pid = process.Id };
        }
        catch (Exception ex)
        {
            logger.ToolResult("run_process", false, ex.Message);
            return new RunProcessResult { Error = $"Failed to start process: {ex.Message}" };
        }
    }
}

public class RunProcessResult
{
    public int? Pid { get; set; }
    public string? Error { get; set; }
}
