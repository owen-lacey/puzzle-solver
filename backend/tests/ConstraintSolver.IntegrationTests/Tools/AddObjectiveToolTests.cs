using FluentAssertions;
using ConstraintSolver.McpServer.Tools;
using Xunit;

namespace ConstraintSolver.IntegrationTests.Tools;

/// <summary>
/// Contract tests for AddObjectiveTool MCP implementation.
/// These tests validate the tool follows MCP protocol and matches the contract specification.
/// Tests MUST fail until AddObjectiveTool is implemented.
/// </summary>
public class AddObjectiveToolTests
{
    [Fact]
    public void AddObjectiveTool_ShouldExist()
    {
        // Arrange & Act & Assert - This will fail until the tool is implemented
        var toolType = typeof(AddObjectiveTool);
        toolType.Should().NotBeNull("AddObjectiveTool class must exist");
    }

    [Fact]
    public void AddObjectiveTool_ShouldAcceptMinimizeObjective()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var minimizeInput = new
        {
            type = "minimize",
            variables = new[] { "x", "y" },
            coefficients = new[] { 2.0, 3.0 }
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(minimizeInput);
        act.Should().NotThrow("AddObjectiveTool should accept minimize objective");
    }

    [Fact]
    public void AddObjectiveTool_ShouldAcceptMaximizeObjective()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var maximizeInput = new
        {
            type = "maximize",
            variables = new[] { "x", "y" },
            coefficients = new[] { 1.0, -1.0 }
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(maximizeInput);
        act.Should().NotThrow("AddObjectiveTool should accept maximize objective");
    }

    [Fact]
    public void AddObjectiveTool_ShouldReturnSuccessForValidObjective()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var validInput = new
        {
            type = "minimize",
            variables = new[] { "x" },
            coefficients = new[] { 1.0 }
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(validInput);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("message");
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue("Valid objective should return success=true");
    }

    [Fact]
    public void AddObjectiveTool_ShouldRejectNonExistentVariable()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var invalidInput = new
        {
            type = "minimize",
            variables = new[] { "nonexistent_var" },
            coefficients = new[] { 1.0 }
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Non-existent variable should return success=false");
    }

    [Fact]
    public void AddObjectiveTool_ShouldRejectMismatchedCoefficients()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var invalidInput = new
        {
            type = "maximize",
            variables = new[] { "x", "y" },         // 2 variables
            coefficients = new[] { 1.0, 2.0, 3.0 } // 3 coefficients - mismatch
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Mismatched coefficients array should return success=false");
    }

    [Fact]
    public void AddObjectiveTool_ShouldRejectInvalidObjectiveType()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var invalidInput = new
        {
            type = "invalid_objective_type",
            variables = new[] { "x" },
            coefficients = new[] { 1.0 }
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Invalid objective type should return success=false");
    }

    [Fact]
    public void AddObjectiveTool_ShouldReplaceExistingObjective()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var firstObjective = new
        {
            type = "minimize",
            variables = new[] { "x" },
            coefficients = new[] { 1.0 }
        };
        var secondObjective = new
        {
            type = "maximize",
            variables = new[] { "y" },
            coefficients = new[] { 2.0 }
        };

        // Act - This will fail until the tool is implemented
        var result1 = tool.Execute(firstObjective);
        var result2 = tool.Execute(secondObjective);

        // Assert
        result1.Should().NotBeNull();
        result2.Should().NotBeNull();
        var success1 = result1.GetProperty("success").GetBoolean();
        var success2 = result2.GetProperty("success").GetBoolean();
        success1.Should().BeTrue("First objective should succeed");
        success2.Should().BeTrue("Second objective should replace first and succeed");
    }

    [Fact]
    public void AddObjectiveTool_ShouldReturnCorrectOutputSchema()
    {
        // Arrange
        var tool = new AddObjectiveTool();
        var validInput = new
        {
            type = "minimize",
            variables = new[] { "x", "y" },
            coefficients = new[] { 2.0, -1.0 }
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
            result.Should().HaveProperty("objective");
            var objective = result.GetProperty("objective");
            objective.Should().HaveProperty("type");
            objective.Should().HaveProperty("expression");
            objective.Should().HaveProperty("variables");
        }
    }
}