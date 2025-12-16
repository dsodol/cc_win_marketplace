# cc_win_plugin

MCP server plugin for Claude Code on Windows. Provides native Windows tools.

## Tools

- **list_files** — List directory contents
- **run_process** — Start a process, returns PID
- **read_file** — Read file contents
- **close_window** — Close window by PID

## Build

dotnet build src/CcWin.csproj
copy out\bin\Debug\net10.0\CcWin.exe .

## Install

See parent marketplace for installation instructions.
