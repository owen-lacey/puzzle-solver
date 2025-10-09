using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Tools;

/// <summary>
/// MCP tool for adding an objective to the problem.
/// </summary>
public class AddObjectiveTool
{
    public void Execute(Problem problem, string expression, bool minimize)
    {
        // TODO: Validate and add objective
        problem.Objective = new Objective(expression, minimize);
    }
}
