using ConstraintSolver.McpServer.Models;
using ConstraintSolver.McpServer.Services;

namespace ConstraintSolver.McpServer.Tools;

/// <summary>
/// MCP tool for adding a variable to the problem.
/// </summary>
public class AddVariableTool
{
    public void Execute(Problem problem, string name, int lowerBound, int upperBound)
    {
        // TODO: Validate and add variable
        problem.Variables.Add(new Variable(name, lowerBound, upperBound));
    }
}
