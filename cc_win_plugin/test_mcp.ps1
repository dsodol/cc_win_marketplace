# Test cc_win MCP server
# Sends JSON-RPC messages via stdin, reads responses from stdout

$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = ".\CcWin.exe"
$psi.RedirectStandardInput = $true
$psi.RedirectStandardOutput = $true
$psi.UseShellExecute = $false
$psi.CreateNoWindow = $true

$process = [System.Diagnostics.Process]::Start($psi)

# Send initialize
$init = '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2024-11-05","capabilities":{},"clientInfo":{"name":"test","version":"1.0"}}}'
$process.StandardInput.WriteLine($init)
Start-Sleep -Milliseconds 500
Write-Host "=== Initialize Response ==="

# Send initialized notification
$initialized = '{"jsonrpc":"2.0","method":"notifications/initialized"}'
$process.StandardInput.WriteLine($initialized)
Start-Sleep -Milliseconds 100

# List tools
$tools = '{"jsonrpc":"2.0","id":2,"method":"tools/list"}'
$process.StandardInput.WriteLine($tools)
Start-Sleep -Milliseconds 500
Write-Host "=== Tools List Response ==="

# Call list_files
$call = '{"jsonrpc":"2.0","id":3,"method":"tools/call","params":{"name":"list_files","arguments":{"path":"."}}}'
$process.StandardInput.WriteLine($call)
Start-Sleep -Milliseconds 500
Write-Host "=== list_files Response ==="

# Read all output
$process.StandardInput.Close()
$output = $process.StandardOutput.ReadToEnd()
Write-Host $output

$process.WaitForExit(5000)
$process.Kill()

Write-Host "`n=== Test Complete ==="
Write-Host "Check logs/cc_win_plugin.log for entries"
