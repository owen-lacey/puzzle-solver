namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents a constraint in the problem (e.g., linear, all-different).
/// </summary>
public class Constraint
{
    public string Type { get; set; } // e.g., "LinearEquality", "AllDifferent"
    public string Expression { get; set; } // Expression string or structured object
    public string[] Variables { get; set; }

    public Constraint(string type, string expression, string[] variables)
    {
        Type = type;
        Expression = expression;
        Variables = variables;
    }
}
