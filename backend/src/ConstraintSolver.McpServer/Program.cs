// See https://aka.ms/new-console-template for more information
using System;
using Microsoft.Extensions.DependencyInjection;
using ConstraintSolver.McpServer.Services;
using ConstraintSolver.McpServer;

namespace ConstraintSolver.McpServer;

/// <summary>
/// Program entry point. Configures DI and starts MCP server.
/// </summary>
public class Program
{
	public static void Main(string[] args)
	{
		var services = new ServiceCollection();
		services.AddSingleton<SessionManager>();
		services.AddSingleton<IConstraintSolver, OrToolsSolver>();
		services.AddSingleton<McpServer>();

		var provider = services.BuildServiceProvider();
		var server = provider.GetRequiredService<McpServer>();

		Console.WriteLine("MCP Constraint Solver Server started.");
		// TODO: Implement server loop, request handling, error handling
	}
}
