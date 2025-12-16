using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using ModelContextProtocol.Server;

namespace CcWin.Tools;

[McpServerToolType]
public static class CloseWindowTool
{
    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    private const uint WM_CLOSE = 0x0010;

    [McpServerTool]
    [Description("Gracefully close a window by PID. Only works for processes started by run_process. Sends WM_CLOSE so the app can clean up properly.")]
    public static CloseWindowResult CloseWindow(
        ProcessTracker tracker,
        AppLogger logger,
        [Description("Process ID returned by run_process")] int pid)
    {
        logger.ToolCall("close_window", new { pid });

        if (!tracker.IsTracked(pid))
        {
            logger.ToolResult("close_window", false, $"Process not tracked: {pid}");
            return new CloseWindowResult { Error = $"Process not tracked: {pid}" };
        }

        try
        {
            var process = Process.GetProcessById(pid);
            if (process.MainWindowHandle != IntPtr.Zero)
            {
                PostMessage(process.MainWindowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                tracker.Remove(pid);
                logger.Info($"Process closed: PID={pid}");
                logger.ToolResult("close_window", true);
                return new CloseWindowResult { Success = true };
            }
            else
            {
                logger.ToolResult("close_window", false, $"No main window: {pid}");
                return new CloseWindowResult { Error = $"Process has no main window: {pid}" };
            }
        }
        catch (ArgumentException)
        {
            tracker.Remove(pid);
            logger.ToolResult("close_window", false, $"Process not found: {pid}");
            return new CloseWindowResult { Error = $"Process not found: {pid}" };
        }
        catch (Exception ex)
        {
            logger.ToolResult("close_window", false, ex.Message);
            return new CloseWindowResult { Error = $"Failed to close window: {ex.Message}" };
        }
    }
}

public class CloseWindowResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
}
