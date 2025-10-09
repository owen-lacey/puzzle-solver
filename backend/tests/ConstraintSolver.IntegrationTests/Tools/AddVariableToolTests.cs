using FluentAssertions;
using ConstraintSolver.McpServer.Tools;
using Xunit;

namespace ConstraintSolver.IntegrationTests.Tools;

/// <summary>
/// Contract tests for AddVariableTool MCP implementation.
/// These tests validate the tool follows MCP protocol and matches the contract specification.
/// Tests MUST fail until AddVariableTool is implemented.
/// </summary>
public class AddVariableToolTests
{
    [Fact]
    public void AddVariableTool_ShouldExist()
    {
        // Arrange & Act & Assert - This will fail until the tool is implemented
        var toolType = typeof(AddVariableTool);
        toolType.Should().NotBeNull("AddVariableTool class must exist");
    }

    [Fact]
    public void AddVariableTool_ShouldAcceptValidInput()
    {
        // Arrange
        var tool = new AddVariableTool();
        var validInput = new
        {
            name = "x",
            min_value = 1,
            max_value = 10
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(validInput);
        act.Should().NotThrow("AddVariableTool should accept valid input");
    }

    [Fact]
    public void AddVariableTool_ShouldReturnSuccessForValidInput()
    {
        // Arrange
        var tool = new AddVariableTool();
        var validInput = new
        {
            name = "x",
            min_value = 1,
            max_value = 10
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(validInput);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("message");
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue("Valid input should return success=true");
    }

    [Fact]
    public void AddVariableTool_ShouldRejectDuplicateVariableName()
    {
        // Arrange
        var tool = new AddVariableTool();
        var input1 = new { name = "x", min_value = 1, max_value = 10 };
        var input2 = new { name = "x", min_value = 5, max_value = 15 }; // Same name

        // Act - This will fail until the tool is implemented
        tool.Execute(input1); // First variable should succeed
        var result = tool.Execute(input2); // Duplicate should fail

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Duplicate variable name should return success=false");
    }

    [Fact]
    public void AddVariableTool_ShouldRejectInvalidDomain()
    {
        // Arrange
        var tool = new AddVariableTool();
        var invalidInput = new
        {
            name = "x",
            min_value = 10,  // min > max - invalid
            max_value = 5
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(invalidInput);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeFalse("Invalid domain (min > max) should return success=false");
    }

    [Fact]
    public void AddVariableTool_ShouldValidateInputSchema()
    {
        // Arrange
        var tool = new AddVariableTool();
        var invalidInputs = new[]
        {
            new { name = "", min_value = 1, max_value = 10 }, // Empty name
            new { name = "123invalid", min_value = 1, max_value = 10 }, // Invalid name pattern
            // Missing required fields tested by JSON schema validation
        };

        // Act & Assert - This will fail until the tool is implemented
        foreach (var invalidInput in invalidInputs)
        {
            var result = tool.Execute(invalidInput);
            result.Should().NotBeNull();
            var success = result.GetProperty("success").GetBoolean();
            success.Should().BeFalse($"Input {invalidInput} should fail validation");
        }
    }

    [Fact]
    public void AddVariableTool_ShouldReturnCorrectOutputSchema()
    {
        // Arrange
        var tool = new AddVariableTool();
        var validInput = new
        {
            name = "y",
            min_value = 0,
            max_value = 100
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
            result.Should().HaveProperty("variable");
            var variable = result.GetProperty("variable");
            variable.Should().HaveProperty("name");
            variable.Should().HaveProperty("min_value");
            variable.Should().HaveProperty("max_value");
            variable.Should().HaveProperty("domain_size");
        }
    }
}