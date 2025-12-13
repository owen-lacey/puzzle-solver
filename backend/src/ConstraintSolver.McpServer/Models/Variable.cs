namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents an integer variable in the constraint problem.
/// </summary>
/// <remarks>
/// Variables define the decision variables in a constraint satisfaction or optimization problem.
/// Each variable has a defined domain (lower and upper bounds) and may have a value assigned after solving.
/// </remarks>
public class Variable
{
    /// <summary>
    /// Gets or sets the name of the variable.
    /// </summary>
    /// <remarks>
    /// The name is used to reference the variable in constraints and objectives.
    /// </remarks>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the lower bound (minimum value) of the variable's domain.
    /// </summary>
    public int LowerBound { get; set; }

    /// <summary>
    /// Gets or sets the upper bound (maximum value) of the variable's domain.
    /// </summary>
    public int UpperBound { get; set; }

    /// <summary>
    /// Gets or sets the assigned value of the variable after solving.
    /// </summary>
    /// <remarks>
    /// This value is null before solving and is populated with the solution value when a solution is found.
    /// </remarks>
    public int? Value { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Variable"/> class.
    /// </summary>
    /// <param name="name">The name of the variable.</param>
    /// <param name="lowerBound">The minimum value the variable can take.</param>
    /// <param name="upperBound">The maximum value the variable can take.</param>
    public Variable(string name, int lowerBound, int upperBound)
    {
        Name = name;
        LowerBound = lowerBound;
        UpperBound = upperBound;
    }
}
