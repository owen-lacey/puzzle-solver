using System.Collections.Generic;

namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents a solution to the constraint problem.
/// </summary>
public class Solution
{
    public Dictionary<string, int> Assignments { get; set; } = new();
    public bool IsSolved { get; set; }
    public bool IsOptimal { get; set; }
    public int? ObjectiveValue { get; set; }
    public string Status { get; set; } // "solved", "infeasible", etc.
}
