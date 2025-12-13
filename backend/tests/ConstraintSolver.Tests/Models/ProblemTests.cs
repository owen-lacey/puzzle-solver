using ConstraintSolver.McpServer.Models;
using Xunit;

namespace ConstraintSolver.Tests.Models;

/// <summary>
/// Unit tests for Problem state management.
/// </summary>
public class ProblemTests
{
    [Fact]
    public void Constructor_ShouldInitializeEmptyCollections()
    {
        // Act
        var problem = new Problem();

        // Assert
        Assert.NotNull(problem.Variables);
        Assert.Empty(problem.Variables);
        Assert.NotNull(problem.Constraints);
        Assert.Empty(problem.Constraints);
        Assert.Null(problem.Objective);
    }

    [Fact]
    public void AddVariable_ShouldIncreaseVariablesCount()
    {
        // Arrange
        var problem = new Problem();
        var variable = new Variable("x", 0, 10);

        // Act
        problem.Variables.Add(variable);

        // Assert
        Assert.Single(problem.Variables);
        Assert.Contains(variable, problem.Variables);
    }

    [Fact]
    public void AddMultipleVariables_ShouldMaintainAllVariables()
    {
        // Arrange
        var problem = new Problem();
        var var1 = new Variable("x", 0, 10);
        var var2 = new Variable("y", 5, 15);
        var var3 = new Variable("z", -10, 10);

        // Act
        problem.Variables.Add(var1);
        problem.Variables.Add(var2);
        problem.Variables.Add(var3);

        // Assert
        Assert.Equal(3, problem.Variables.Count);
        Assert.Contains(var1, problem.Variables);
        Assert.Contains(var2, problem.Variables);
        Assert.Contains(var3, problem.Variables);
    }

    [Fact]
    public void AddConstraint_ShouldIncreaseConstraintsCount()
    {
        // Arrange
        var problem = new Problem();
        var constraint = new Constraint("LinearEquality", "x + y = 10", new[] { "x", "y" });

        // Act
        problem.Constraints.Add(constraint);

        // Assert
        Assert.Single(problem.Constraints);
        Assert.Contains(constraint, problem.Constraints);
    }

    [Fact]
    public void AddMultipleConstraints_ShouldMaintainAllConstraints()
    {
        // Arrange
        var problem = new Problem();
        var c1 = new Constraint("LinearEquality", "x + y = 10", new[] { "x", "y" });
        var c2 = new Constraint("AllDifferent", "all_different", new[] { "x", "y", "z" });

        // Act
        problem.Constraints.Add(c1);
        problem.Constraints.Add(c2);

        // Assert
        Assert.Equal(2, problem.Constraints.Count);
        Assert.Contains(c1, problem.Constraints);
        Assert.Contains(c2, problem.Constraints);
    }

    [Fact]
    public void SetObjective_ShouldReplaceExistingObjective()
    {
        // Arrange
        var problem = new Problem();
        var objective1 = new Objective("x + y", true);
        var objective2 = new Objective("2*x - y", false);

        // Act
        problem.Objective = objective1;
        Assert.Equal(objective1, problem.Objective);

        problem.Objective = objective2;

        // Assert
        Assert.Equal(objective2, problem.Objective);
        Assert.NotEqual(objective1, problem.Objective);
    }

    [Fact]
    public void ClearVariables_ShouldRemoveAllVariables()
    {
        // Arrange
        var problem = new Problem();
        problem.Variables.Add(new Variable("x", 0, 10));
        problem.Variables.Add(new Variable("y", 0, 10));

        // Act
        problem.Variables.Clear();

        // Assert
        Assert.Empty(problem.Variables);
    }

    [Fact]
    public void ClearConstraints_ShouldRemoveAllConstraints()
    {
        // Arrange
        var problem = new Problem();
        problem.Constraints.Add(new Constraint("LinearEquality", "x = 5", new[] { "x" }));
        problem.Constraints.Add(new Constraint("LinearEquality", "y = 10", new[] { "y" }));

        // Act
        problem.Constraints.Clear();

        // Assert
        Assert.Empty(problem.Constraints);
    }

    [Fact]
    public void SetObjectiveToNull_ShouldRemoveObjective()
    {
        // Arrange
        var problem = new Problem();
        problem.Objective = new Objective("x + y", true);

        // Act
        problem.Objective = null;

        // Assert
        Assert.Null(problem.Objective);
    }

    [Fact]
    public void ProblemState_ShouldMaintainIndependentCollections()
    {
        // Arrange
        var problem = new Problem();
        var variable = new Variable("x", 0, 10);
        var constraint = new Constraint("LinearEquality", "x = 5", new[] { "x" });
        var objective = new Objective("x", true);

        // Act
        problem.Variables.Add(variable);
        problem.Constraints.Add(constraint);
        problem.Objective = objective;

        // Assert
        Assert.Single(problem.Variables);
        Assert.Single(problem.Constraints);
        Assert.NotNull(problem.Objective);
    }

    [Fact]
    public void RemoveVariable_ShouldDecreaseVariablesCount()
    {
        // Arrange
        var problem = new Problem();
        var var1 = new Variable("x", 0, 10);
        var var2 = new Variable("y", 0, 10);
        problem.Variables.Add(var1);
        problem.Variables.Add(var2);

        // Act
        problem.Variables.Remove(var1);

        // Assert
        Assert.Single(problem.Variables);
        Assert.DoesNotContain(var1, problem.Variables);
        Assert.Contains(var2, problem.Variables);
    }

    [Fact]
    public void RemoveConstraint_ShouldDecreaseConstraintsCount()
    {
        // Arrange
        var problem = new Problem();
        var c1 = new Constraint("LinearEquality", "x = 5", new[] { "x" });
        var c2 = new Constraint("LinearEquality", "y = 10", new[] { "y" });
        problem.Constraints.Add(c1);
        problem.Constraints.Add(c2);

        // Act
        problem.Constraints.Remove(c1);

        // Assert
        Assert.Single(problem.Constraints);
        Assert.DoesNotContain(c1, problem.Constraints);
        Assert.Contains(c2, problem.Constraints);
    }

    [Fact]
    public void ComplexProblem_ShouldMaintainAllComponents()
    {
        // Arrange & Act
        var problem = new Problem();

        // Add 5 variables
        for (int i = 0; i < 5; i++)
        {
            problem.Variables.Add(new Variable($"x{i}", 0, 100));
        }

        // Add 3 constraints
        problem.Constraints.Add(new Constraint("LinearEquality", "x0 + x1 = 10", new[] { "x0", "x1" }));
        problem.Constraints.Add(new Constraint("AllDifferent", "all_different", new[] { "x2", "x3", "x4" }));
        problem.Constraints.Add(new Constraint("LessThan", "x0 < x2", new[] { "x0", "x2" }));

        // Set objective
        problem.Objective = new Objective("x0 + x1 + x2", true);

        // Assert
        Assert.Equal(5, problem.Variables.Count);
        Assert.Equal(3, problem.Constraints.Count);
        Assert.NotNull(problem.Objective);
        Assert.True(problem.Objective.Minimize);
    }
}
