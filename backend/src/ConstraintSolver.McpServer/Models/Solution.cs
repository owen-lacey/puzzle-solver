using System.Collections.Generic;

namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents a solution to the constraint problem.
/// </summary>
/// <remarks>
/// The solution contains the result of solving a constraint problem, including:
/// - Variable assignments (if a solution was found)
/// - Solution status and optimality information
/// - Objective value (for optimization problems)
/// </remarks>
public class Solution
{
    /// <summary>
    /// Gets or sets the dictionary mapping variable names to their assigned values.
    /// </summary>
    /// <remarks>
    /// Empty if no solution was found. Contains all variable assignments if solved.
    /// </remarks>
    public Dictionary<string, int> Assignments { get; set; } = new();

    /// <summary>
    /// Gets or sets a value indicating whether a solution was found.
    /// </summary>
    /// <remarks>
    /// True if the problem has at least one feasible solution, false if infeasible or unsolved.
    /// </remarks>
    public bool IsSolved { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the solution is optimal.
    /// </summary>
    /// <remarks>
    /// Only relevant for optimization problems. True if the objective value is provably optimal.
    /// </remarks>
    public bool IsOptimal { get; set; }

    /// <summary>
    /// Gets or sets the value of the objective function for this solution.
    /// </summary>
    /// <remarks>
    /// Null if there is no objective or no solution was found.
    /// </remarks>
    public int? ObjectiveValue { get; set; }

    /// <summary>
    /// Gets or sets the status of the solution.
    /// </summary>
    /// <remarks>
    /// Common values include: "solved", "optimal", "infeasible", "unbounded", "timeout", "unsolved".
    /// </remarks>
    public string Status { get; set; }
}
