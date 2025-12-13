using System.Collections.Generic;

namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents a constraint satisfaction/optimization problem.
/// </summary>
/// <remarks>
/// A problem consists of:
/// - Variables: The decision variables with their domains
/// - Constraints: The relationships that must be satisfied
/// - Objective: Optional optimization goal (minimize or maximize)
/// </remarks>
public class Problem
{
    /// <summary>
    /// Gets or sets the list of variables in the problem.
    /// </summary>
    public List<Variable> Variables { get; set; } = new();

    /// <summary>
    /// Gets or sets the list of constraints in the problem.
    /// </summary>
    public List<Constraint> Constraints { get; set; } = new();

    /// <summary>
    /// Gets or sets the optimization objective.
    /// </summary>
    /// <remarks>
    /// If null, this is a constraint satisfaction problem (find any solution).
    /// If set, this is an optimization problem (find the best solution).
    /// </remarks>
    public Objective? Objective { get; set; }
}
