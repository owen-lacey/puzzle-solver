using ConstraintSolver.McpServer.Models;
using ConstraintSolver.McpServer.Services;

namespace ConstraintSolver.McpServer.Tools;

/// <summary>
/// MCP tool for solving the problem.
/// </summary>
public class SolveTool
{
    private readonly IConstraintSolver _solver;

    public SolveTool(IConstraintSolver solver)
    {
        _solver = solver;
    }

    public Solution Execute(Problem problem)
    {
        // TODO: Call solver and return solution
        return _solver.Solve(problem);
    }
}
