using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using CcWin;

// Capture project directory at startup
var projectDirectory = Directory.GetCurrentDirectory();
var logger = new AppLogger(projectDirectory);
var processTracker = new ProcessTracker();
var projectContext = new ProjectContext(projectDirectory);

logger.Info("Plugin started");

var builder = Host.CreateEmptyApplicationBuilder(settings: null);

builder.Services.AddSingleton(projectContext);
builder.Services.AddSingleton(processTracker);
builder.Services.AddSingleton(logger);
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
