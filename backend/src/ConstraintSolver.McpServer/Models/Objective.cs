namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents an objective function for optimization.
/// </summary>
public class Objective
{
    public string Expression { get; set; } // e.g., "2*x + 3*y"
    public bool Minimize { get; set; }

    public Objective(string expression, bool minimize)
    {
        Expression = expression;
        Minimize = minimize;
    }
}
