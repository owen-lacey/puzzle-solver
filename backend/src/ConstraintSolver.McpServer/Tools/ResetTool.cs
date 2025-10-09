using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Tools;

/// <summary>
/// MCP tool for resetting the problem state.
/// </summary>
public class ResetTool
{
    public void Execute(Problem problem)
    {
        // TODO: Reset problem state
        problem.Variables.Clear();
        problem.Constraints.Clear();
        problem.Objective = null;
    }
}
