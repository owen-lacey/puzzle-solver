using ConstraintSolver.McpServer.Models;
using ConstraintSolver.McpServer.Services;
using ConstraintSolver.McpServer.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace ConstraintSolver.McpServer;

/// <summary>
/// Main MCP server class. Handles tool dispatch and session management.
/// </summary>
public class McpServer
{
    private readonly SessionManager _sessionManager;
    private readonly IConstraintSolver _solver;

    public McpServer(SessionManager sessionManager, IConstraintSolver solver)
    {
        _sessionManager = sessionManager;
        _solver = solver;
    }

    // Example: Dispatch tool calls (simplified)
    public Solution Solve(string sessionId)
    {
        var problem = _sessionManager.GetOrCreateSession(sessionId);
        var solveTool = new SolveTool(_solver);
        return solveTool.Execute(problem);
    }

    // ...other tool dispatch methods...
}
