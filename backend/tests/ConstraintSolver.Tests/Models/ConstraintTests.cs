using ConstraintSolver.McpServer.Models;
using Xunit;

namespace ConstraintSolver.Tests.Models;

/// <summary>
/// Unit tests for Constraint model validation.
/// </summary>
public class ConstraintTests
{
    [Fact]
    public void Constructor_ShouldCreateConstraint_WithValidParameters()
    {
        // Arrange
        var type = "LinearEquality";
        var expression = "x + y = 10";
        var variables = new[] { "x", "y" };

        // Act
        var constraint = new Constraint(type, expression, variables);

        // Assert
        Assert.Equal(type, constraint.Type);
        Assert.Equal(expression, constraint.Expression);
        Assert.Equal(variables, constraint.Variables);
    }

    [Theory]
    [InlineData("LinearEquality")]
    [InlineData("AllDifferent")]
    [InlineData("LessThan")]
    [InlineData("GreaterThan")]
    public void Constructor_ShouldAcceptDifferentConstraintTypes(string type)
    {
        // Arrange & Act
        var constraint = new Constraint(type, "expr", new[] { "x" });

        // Assert
        Assert.Equal(type, constraint.Type);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Constructor_ShouldAcceptNullOrEmptyType_AsCurrentImplementationDoesNotValidate(string type)
    {
        // Note: Current implementation does not validate type
        // This test documents the current behavior
        var constraint = new Constraint(type, "expr", new[] { "x" });
        Assert.Equal(type, constraint.Type);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Constructor_ShouldAcceptNullOrEmptyExpression_AsCurrentImplementationDoesNotValidate(string expression)
    {
        // Note: Current implementation does not validate expression
        // This test documents the current behavior
        var constraint = new Constraint("LinearEquality", expression, new[] { "x" });
        Assert.Equal(expression, constraint.Expression);
    }

    [Fact]
    public void Constructor_ShouldAcceptEmptyVariablesArray()
    {
        // Arrange
        var variables = new string[0];

        // Act
        var constraint = new Constraint("LinearEquality", "constant", variables);

        // Assert
        Assert.Empty(constraint.Variables);
    }

    [Fact]
    public void Constructor_ShouldAcceptNullVariablesArray_AsCurrentImplementationDoesNotValidate()
    {
        // Note: Current implementation does not validate variables array
        // This test documents the current behavior
        var constraint = new Constraint("LinearEquality", "expr", null);
        Assert.Null(constraint.Variables);
    }

    [Fact]
    public void Constructor_ShouldAcceptMultipleVariables()
    {
        // Arrange
        var variables = new[] { "x", "y", "z", "w" };

        // Act
        var constraint = new Constraint("AllDifferent", "all_different", variables);

        // Assert
        Assert.Equal(4, constraint.Variables.Length);
        Assert.Equal(variables, constraint.Variables);
    }

    [Fact]
    public void Constructor_ShouldAcceptVariablesWithDuplicateNames()
    {
        // Note: Current implementation does not validate uniqueness
        var variables = new[] { "x", "x", "y" };
        var constraint = new Constraint("LinearEquality", "expr", variables);
        Assert.Equal(variables, constraint.Variables);
    }

    [Fact]
    public void Properties_AreSettable()
    {
        // Arrange
        var constraint = new Constraint("LinearEquality", "x + y = 10", new[] { "x", "y" });

        // Act
        constraint.Type = "AllDifferent";
        constraint.Expression = "all_different";
        constraint.Variables = new[] { "a", "b", "c" };

        // Assert
        Assert.Equal("AllDifferent", constraint.Type);
        Assert.Equal("all_different", constraint.Expression);
        Assert.Equal(new[] { "a", "b", "c" }, constraint.Variables);
    }

    [Fact]
    public void ComplexExpression_ShouldBeStoredCorrectly()
    {
        // Arrange
        var complexExpression = "2*x + 3*y - z <= 100";

        // Act
        var constraint = new Constraint("LinearInequality", complexExpression, new[] { "x", "y", "z" });

        // Assert
        Assert.Equal(complexExpression, constraint.Expression);
    }
}
