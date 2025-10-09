using System.Collections.Generic;

namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents a constraint satisfaction/optimization problem.
/// </summary>
public class Problem
{
    public List<Variable> Variables { get; set; } = new();
    public List<Constraint> Constraints { get; set; } = new();
    public Objective? Objective { get; set; }
}
