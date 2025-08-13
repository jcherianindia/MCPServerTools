using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net.Http.Headers;
using ModelContextProtocol.Server; // MCP Server namespace
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using MCPServer;
using WeatherToolsServer;
using MyMCP;


// Create builder with defaults and load config from appsettings.json automatically
var builder = Host.CreateApplicationBuilder(args);

// Register MCP server with stdio transport & tools from this assembly
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly(typeof(Program).Assembly);

builder.Services.AddHttpClient();
 builder.Services.AddSingleton<MonkeyService>();
 
var app = builder.Build();

await app.RunAsync();
