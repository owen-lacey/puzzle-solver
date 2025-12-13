using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ConstraintSolver.McpServer.Services;
using ConstraintSolver.McpServer.Tools;

namespace ConstraintSolver.McpServer;

/// <summary>
/// Program entry point. Configures DI and starts MCP server.
/// </summary>
public class Program
{
	public static void Main(string[] args)
	{
		var services = new ServiceCollection();

		// Configure logging
		services.AddLogging(builder =>
		{
			builder.AddConsole();
			builder.SetMinimumLevel(LogLevel.Information);
		});

		// Register core services
		services.AddSingleton<SessionManager>();
		services.AddSingleton<IConstraintSolver, OrToolsSolver>();

		// Register all MCP tools
		services.AddSingleton<AddVariableTool>();
		services.AddSingleton<AddConstraintTool>();
		services.AddSingleton<AddObjectiveTool>();
		services.AddSingleton<SolveTool>();
		services.AddSingleton<ResetTool>();
		services.AddSingleton<StatusTool>();

		// Register MCP server
		services.AddSingleton<McpServer>();

		var provider = services.BuildServiceProvider();
		var logger = provider.GetRequiredService<ILogger<Program>>();

		try
		{
			var server = provider.GetRequiredService<McpServer>();
			logger.LogInformation("MCP Constraint Solver Server started successfully");

			// TODO: Implement server loop and request handling
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Failed to start MCP Constraint Solver Server");
			throw;
		}
	}
}
