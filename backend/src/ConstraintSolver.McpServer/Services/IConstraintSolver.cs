using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Services;

/// <summary>
/// Interface for constraint solver implementations.
/// </summary>
public interface IConstraintSolver
{
    Solution Solve(Problem problem);
}
