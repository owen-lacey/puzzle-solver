namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents an objective function for optimization.
/// </summary>
/// <remarks>
/// The objective defines what to optimize (minimize or maximize) in the problem.
/// The solver will find a solution that satisfies all constraints while optimizing this objective.
/// </remarks>
public class Objective
{
    /// <summary>
    /// Gets or sets the objective function expression.
    /// </summary>
    /// <remarks>
    /// The expression should be a linear combination of variables, e.g., "2*x + 3*y" or "x + y + z".
    /// </remarks>
    public string Expression { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to minimize the objective.
    /// </summary>
    /// <remarks>
    /// True to minimize the objective function, false to maximize it.
    /// </remarks>
    public bool Minimize { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Objective"/> class.
    /// </summary>
    /// <param name="expression">The objective function expression.</param>
    /// <param name="minimize">True to minimize, false to maximize.</param>
    public Objective(string expression, bool minimize)
    {
        Expression = expression;
        Minimize = minimize;
    }
}
