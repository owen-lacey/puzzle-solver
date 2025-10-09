using FluentAssertions;
using ConstraintSolver.McpServer.Tools;
using Xunit;

namespace ConstraintSolver.IntegrationTests.Tools;

/// <summary>
/// Contract tests for ResetProblemTool MCP implementation.
/// These tests validate the tool follows MCP protocol and matches the contract specification.
/// Tests MUST fail until ResetProblemTool is implemented.
/// </summary>
public class ResetProblemToolTests
{
    [Fact]
    public void ResetProblemTool_ShouldExist()
    {
        // Arrange & Act & Assert - This will fail until the tool is implemented
        var toolType = typeof(ResetProblemTool);
        toolType.Should().NotBeNull("ResetProblemTool class must exist");
    }

    [Fact]
    public void ResetProblemTool_ShouldAcceptEmptyInput()
    {
        // Arrange
        var tool = new ResetProblemTool();
        var emptyInput = new { }; // Per contract - empty object

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(emptyInput);
        act.Should().NotThrow("ResetProblemTool should accept empty input");
    }

    [Fact]
    public void ResetProblemTool_ShouldReturnSuccessAlways()
    {
        // Arrange
        var tool = new ResetProblemTool();
        var input = new { };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(input);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("message");
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue("Reset should always return success=true");
    }

    [Fact]
    public void ResetProblemTool_ShouldClearEmptyProblem()
    {
        // Arrange
        var tool = new ResetProblemTool();
        var input = new { };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(input);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("cleared");
        var cleared = result.GetProperty("cleared");
        cleared.Should().HaveProperty("variables_count");
        cleared.Should().HaveProperty("constraints_count");
        cleared.Should().HaveProperty("had_objective");
        
        // For empty problem
        var variablesCount = cleared.GetProperty("variables_count").GetInt32();
        var constraintsCount = cleared.GetProperty("constraints_count").GetInt32();
        var hadObjective = cleared.GetProperty("had_objective").GetBoolean();
        
        variablesCount.Should().Be(0, "Empty problem should have 0 variables");
        constraintsCount.Should().Be(0, "Empty problem should have 0 constraints");
        hadObjective.Should().BeFalse("Empty problem should not have objective");
    }

    [Fact]
    public void ResetProblemTool_ShouldClearPopulatedProblem()
    {
        // Arrange
        var tool = new ResetProblemTool();
        // This test assumes some variables/constraints have been added to the session
        var input = new { };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(input);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("cleared");
        
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue("Reset should succeed even with populated problem");
        
        var cleared = result.GetProperty("cleared");
        cleared.Should().HaveProperty("variables_count");
        cleared.Should().HaveProperty("constraints_count");
        cleared.Should().HaveProperty("had_objective");
    }

    [Fact]
    public void ResetProblemTool_ShouldIgnoreAdditionalProperties()
    {
        // Arrange
        var tool = new ResetProblemTool();
        var inputWithExtra = new 
        { 
            extra_property = "should_be_ignored",
            another_property = 123
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(inputWithExtra);
        act.Should().NotThrow("ResetProblemTool should ignore additional properties");
    }

    [Fact]
    public void ResetProblemTool_ShouldReturnCorrectOutputSchema()
    {
        // Arrange
        var tool = new ResetProblemTool();
        var input = new { };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(input);

        // Assert - Validate output matches contract schema
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("message");
        result.Should().HaveProperty("cleared");
        
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue();
        
        var message = result.GetProperty("message").GetString();
        message.Should().NotBeNullOrEmpty();
        
        var cleared = result.GetProperty("cleared");
        cleared.Should().HaveProperty("variables_count");
        cleared.Should().HaveProperty("constraints_count");
        cleared.Should().HaveProperty("had_objective");
        
        // All counts should be non-negative integers
        var variablesCount = cleared.GetProperty("variables_count").GetInt32();
        var constraintsCount = cleared.GetProperty("constraints_count").GetInt32();
        
        variablesCount.Should().BeGreaterOrEqualTo(0);
        constraintsCount.Should().BeGreaterOrEqualTo(0);
    }

    [Fact]
    public void ResetProblemTool_ShouldBeIdempotent()
    {
        // Arrange
        var tool = new ResetProblemTool();
        var input = new { };

        // Act - This will fail until the tool is implemented
        var result1 = tool.Execute(input);
        var result2 = tool.Execute(input);

        // Assert - Both calls should succeed and return similar results
        result1.Should().NotBeNull();
        result2.Should().NotBeNull();
        
        var success1 = result1.GetProperty("success").GetBoolean();
        var success2 = result2.GetProperty("success").GetBoolean();
        
        success1.Should().BeTrue("First reset should succeed");
        success2.Should().BeTrue("Second reset should succeed (idempotent)");
        
        // After first reset, second reset should show empty counts
        var cleared2 = result2.GetProperty("cleared");
        var variablesCount2 = cleared2.GetProperty("variables_count").GetInt32();
        var constraintsCount2 = cleared2.GetProperty("constraints_count").GetInt32();
        var hadObjective2 = cleared2.GetProperty("had_objective").GetBoolean();
        
        variablesCount2.Should().Be(0, "Second reset should show 0 variables");
        constraintsCount2.Should().Be(0, "Second reset should show 0 constraints");
        hadObjective2.Should().BeFalse("Second reset should show no objective");
    }
}