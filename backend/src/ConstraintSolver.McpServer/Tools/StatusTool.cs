using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Tools;

/// <summary>
/// MCP tool for reporting problem status.
/// </summary>
public class StatusTool
{
    public string Execute(Solution solution)
    {
        // TODO: Return solution status
        return solution.Status;
    }
}
