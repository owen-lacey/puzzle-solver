namespace ConstraintSolver.McpServer.Models;

/// <summary>
/// Represents an integer variable in the constraint problem.
/// </summary>
public class Variable
{
    public string Name { get; set; }
    public int LowerBound { get; set; }
    public int UpperBound { get; set; }
    public int? Value { get; set; }

    public Variable(string name, int lowerBound, int upperBound)
    {
        Name = name;
        LowerBound = lowerBound;
        UpperBound = upperBound;
    }
}
