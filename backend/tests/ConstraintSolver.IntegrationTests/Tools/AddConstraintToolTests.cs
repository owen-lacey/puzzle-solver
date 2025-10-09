using FluentAssertions;
using ConstraintSolver.McpServer.Tools;
using Xunit;

namespace ConstraintSolver.IntegrationTests.Tools;

/// <summary>
/// Contract tests for AddConstraintTool MCP implementation.
/// These tests validate the tool follows MCP protocol and matches the contract specification.
/// Tests MUST fail until AddConstraintTool is implemented.
/// </summary>
public class AddConstraintToolTests
{
    [Fact]
    public void AddConstraintTool_ShouldExist()
    {
        // Arrange & Act & Assert - This will fail until the tool is implemented
        var toolType = typeof(AddConstraintTool);
        toolType.Should().NotBeNull("AddConstraintTool class must exist");
    }

    [Fact]
    public void AddConstraintTool_ShouldAcceptLinearEqualConstraint()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var linearEqualInput = new
        {
            type = "linear_equal",
            variables = new[] { "x", "y" },
            coefficients = new[] { 1, 1 },
            value = 10
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(linearEqualInput);
        act.Should().NotThrow("AddConstraintTool should accept linear_equal constraint");
    }

    [Fact]
    public void AddConstraintTool_ShouldAcceptAllDifferentConstraint()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var allDifferentInput = new
        {
            type = "all_different",
            variables = new[] { "a", "b", "c" }
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(allDifferentInput);
        act.Should().NotThrow("AddConstraintTool should accept all_different constraint");
    }

    [Fact]
    public void AddConstraintTool_ShouldReturnSuccessForValidConstraint()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var validInput = new
        {
            type = "linear_less_equal",
            variables = new[] { "x" },
            coefficients = new[] { 1 },
            value = 5
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(validInput);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("message");
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue("Valid constraint should return success=true");
    }

    [Fact]
    public void AddConstraintTool_ShouldRejectNonExistentVariable()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var invalidInput = new
        {
            type = "linear_equal",
            variables = new[] { "nonexistent_var" },
            coefficients = new[] { 1 },
            value = 5
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Non-existent variable should return success=false");
    }

    [Fact]
    public void AddConstraintTool_ShouldRejectMismatchedCoefficients()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var invalidInput = new
        {
            type = "linear_equal",
            variables = new[] { "x", "y" },      // 2 variables
            coefficients = new[] { 1, 2, 3 },    // 3 coefficients - mismatch
            value = 10
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Mismatched coefficients array should return success=false");
    }

    [Fact]
    public void AddConstraintTool_ShouldValidateConstraintTypes()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var validTypes = new[]
        {
            "linear_equal",
            "linear_not_equal",
            "linear_less_equal",
            "linear_greater_equal",
            "all_different",
            "bool_or",
            "bool_and",
            "implication",
            "element"
        };

        // Act & Assert - This will fail until the tool is implemented
        foreach (var constraintType in validTypes)
        {
            var input = new
            {
                type = constraintType,
                variables = new[] { "x" }
            };
            
            Action act = () => tool.Execute(input);
            act.Should().NotThrow($"Constraint type '{constraintType}' should be accepted");
        }
    }

    [Fact]
    public void AddConstraintTool_ShouldRejectInvalidConstraintType()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var invalidInput = new
        {
            type = "invalid_constraint_type",
            variables = new[] { "x" }
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Invalid constraint type should return success=false");
    }

    [Fact]
    public void AddConstraintTool_ShouldReturnCorrectOutputSchema()
    {
        // Arrange
        var tool = new AddConstraintTool();
        var validInput = new
        {
            type = "linear_greater_equal",
            variables = new[] { "x", "y" },
            coefficients = new[] { 1, 1 },
            value = 5
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(validInput);

        // Assert - Validate output matches contract schema
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("message");
        
        var success = result.GetProperty("success").GetBoolean();
        if (success)
        {
            result.Should().HaveProperty("constraint_id");
            result.Should().HaveProperty("description");
        }
    }
}