using ConstraintSolver.McpServer.Models;
using Xunit;

namespace ConstraintSolver.Tests.Models;

/// <summary>
/// Unit tests for Variable model validation.
/// </summary>
public class VariableTests
{
    [Fact]
    public void Constructor_ShouldCreateVariable_WithValidParameters()
    {
        // Arrange
        var name = "x";
        var lowerBound = 0;
        var upperBound = 10;

        // Act
        var variable = new Variable(name, lowerBound, upperBound);

        // Assert
        Assert.Equal(name, variable.Name);
        Assert.Equal(lowerBound, variable.LowerBound);
        Assert.Equal(upperBound, variable.UpperBound);
        Assert.Null(variable.Value);
    }

    [Theory]
    [InlineData("", 0, 10)]
    [InlineData(null, 0, 10)]
    [InlineData("   ", 0, 10)]
    public void Constructor_ShouldAcceptInvalidName_AsCurrentImplementationDoesNotValidate(string name, int lowerBound, int upperBound)
    {
        // Note: Current implementation does not validate name
        // This test documents the current behavior
        var variable = new Variable(name, lowerBound, upperBound);
        Assert.Equal(name, variable.Name);
    }

    [Fact]
    public void Constructor_ShouldAllowLowerBoundEqualToUpperBound()
    {
        // Arrange & Act
        var variable = new Variable("x", 5, 5);

        // Assert
        Assert.Equal(5, variable.LowerBound);
        Assert.Equal(5, variable.UpperBound);
    }

    [Fact]
    public void Constructor_ShouldAllowNegativeBounds()
    {
        // Arrange & Act
        var variable = new Variable("x", -10, 10);

        // Assert
        Assert.Equal(-10, variable.LowerBound);
        Assert.Equal(10, variable.UpperBound);
    }

    [Fact]
    public void Constructor_ShouldAllowUpperBoundLessThanLowerBound_AsCurrentImplementationDoesNotValidate()
    {
        // Note: Current implementation does not validate bounds order
        // This test documents the current behavior
        var variable = new Variable("x", 10, 0);
        Assert.Equal(10, variable.LowerBound);
        Assert.Equal(0, variable.UpperBound);
    }

    [Fact]
    public void Value_ShouldBeNullByDefault()
    {
        // Arrange & Act
        var variable = new Variable("x", 0, 10);

        // Assert
        Assert.Null(variable.Value);
    }

    [Fact]
    public void Value_CanBeSet_ToValidValue()
    {
        // Arrange
        var variable = new Variable("x", 0, 10);

        // Act
        variable.Value = 5;

        // Assert
        Assert.Equal(5, variable.Value);
    }

    [Fact]
    public void Value_CanBeSet_ToValueOutsideBounds()
    {
        // Note: Current implementation does not validate value against bounds
        // This test documents the current behavior
        var variable = new Variable("x", 0, 10);
        variable.Value = 100;
        Assert.Equal(100, variable.Value);
    }

    [Fact]
    public void Properties_AreSettable()
    {
        // Arrange
        var variable = new Variable("x", 0, 10);

        // Act
        variable.Name = "y";
        variable.LowerBound = 5;
        variable.UpperBound = 15;
        variable.Value = 7;

        // Assert
        Assert.Equal("y", variable.Name);
        Assert.Equal(5, variable.LowerBound);
        Assert.Equal(15, variable.UpperBound);
        Assert.Equal(7, variable.Value);
    }
}
