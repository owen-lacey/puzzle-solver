namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents a constraint in the problem (e.g., linear, all-different).
/// </summary>
/// <remarks>
/// Constraints define relationships and restrictions between variables that must be satisfied.
/// Supported constraint types include LinearEquality, AllDifferent, LessThan, GreaterThan, and more.
/// </remarks>
public class Constraint
{
    /// <summary>
    /// Gets or sets the type of constraint.
    /// </summary>
    /// <remarks>
    /// Common types include: "LinearEquality", "AllDifferent", "LessThan", "GreaterThan", "LessThanOrEqual", "GreaterThanOrEqual".
    /// </remarks>
    public string Type { get; set; }

    /// <summary>
    /// Gets or sets the constraint expression.
    /// </summary>
    /// <remarks>
    /// The expression format depends on the constraint type. For example:
    /// - LinearEquality: "x + y = 10"
    /// - AllDifferent: "all_different"
    /// - LessThan: "x &lt; y"
    /// </remarks>
    public string Expression { get; set; }

    /// <summary>
    /// Gets or sets the array of variable names involved in this constraint.
    /// </summary>
    public string[] Variables { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Constraint"/> class.
    /// </summary>
    /// <param name="type">The type of constraint.</param>
    /// <param name="expression">The constraint expression.</param>
    /// <param name="variables">The variable names involved in the constraint.</param>
    public Constraint(string type, string expression, string[] variables)
    {
        Type = type;
        Expression = expression;
        Variables = variables;
    }
}
