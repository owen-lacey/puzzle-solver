using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Services;

/// <summary>
/// Interface for constraint solver implementations.
/// </summary>
/// <remarks>
/// Implementers of this interface provide the core solving logic for constraint satisfaction
/// and optimization problems. The solver should support various constraint types and optimization objectives.
/// </remarks>
public interface IConstraintSolver
{
    /// <summary>
    /// Solves the given constraint problem.
    /// </summary>
    /// <param name="problem">The problem to solve, containing variables, constraints, and optionally an objective.</param>
    /// <returns>A <see cref="Solution"/> object containing the result, including variable assignments and status.</returns>
    /// <remarks>
    /// The solver should attempt to find a solution that satisfies all constraints.
    /// If an objective is specified, it should find the optimal solution.
    /// The method should complete within a reasonable timeout (typically 1 minute for problems with 100+ variables).
    /// </remarks>
    Solution Solve(Problem problem);
}
