using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Services;

/// <summary>
/// Google OR-Tools based solver implementation.
/// </summary>
public class OrToolsSolver : IConstraintSolver
{
    public Solution Solve(Problem problem)
    {
        // TODO: Implement using Google OR-Tools
        // Placeholder implementation for TDD
        return new Solution { IsSolved = false, Status = "unsolved" };
    }
}
