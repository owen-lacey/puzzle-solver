using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Tools;

/// <summary>
/// MCP tool for adding a constraint to the problem.
/// </summary>
public class AddConstraintTool
{
    public void Execute(Problem problem, string type, string expression, string[] variables)
    {
        // TODO: Validate and add constraint
        problem.Constraints.Add(new Constraint(type, expression, variables));
    }
}
