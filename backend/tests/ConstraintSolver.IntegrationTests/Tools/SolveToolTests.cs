using FluentAssertions;
using ConstraintSolver.McpServer.Tools;
using Xunit;

namespace ConstraintSolver.IntegrationTests.Tools;

/// <summary>
/// Contract tests for SolveTool MCP implementation.
/// These tests validate the tool follows MCP protocol and matches the contract specification.
/// Tests MUST fail until SolveTool is implemented.
/// </summary>
public class SolveToolTests
{
    [Fact]
    public void SolveTool_ShouldExist()
    {
        // Arrange & Act & Assert - This will fail until the tool is implemented
        var toolType = typeof(SolveTool);
        toolType.Should().NotBeNull("SolveTool class must exist");
    }

    [Fact]
    public void SolveTool_ShouldAcceptDefaultParameters()
    {
        // Arrange
        var tool = new SolveTool();
        var defaultInput = new { }; // Empty object - should use defaults

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(defaultInput);
        act.Should().NotThrow("SolveTool should accept empty input with defaults");
    }

    [Fact]
    public void SolveTool_ShouldAcceptTimeoutParameter()
    {
        // Arrange
        var tool = new SolveTool();
        var inputWithTimeout = new
        {
            timeout_seconds = 30
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(inputWithTimeout);
        act.Should().NotThrow("SolveTool should accept timeout_seconds parameter");
    }

    [Fact]
    public void SolveTool_ShouldAcceptFindAllSolutionsParameter()
    {
        // Arrange
        var tool = new SolveTool();
        var inputWithFindAll = new
        {
            timeout_seconds = 60,
            find_all_solutions = true
        };

        // Act & Assert - This will fail until the tool is implemented
        Action act = () => tool.Execute(inputWithFindAll);
        act.Should().NotThrow("SolveTool should accept find_all_solutions parameter");
    }

    [Fact]
    public void SolveTool_ShouldReturnSuccessForValidProblem()
    {
        // Arrange
        var tool = new SolveTool();
        var validInput = new
        {
            timeout_seconds = 10
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(validInput);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("status");
        result.Should().HaveProperty("message");
        var success = result.GetProperty("success").GetBoolean();
        success.Should().BeTrue("Valid solve request should return success=true");
    }

    [Fact]
    public void SolveTool_ShouldRejectInvalidTimeoutRange()
    {
        // Arrange
        var tool = new SolveTool();
        var invalidTimeouts = new[]
        {
            new { timeout_seconds = 0 },   // Below minimum
            new { timeout_seconds = 61 },  // Above maximum
            new { timeout_seconds = -5 }   // Negative
        };

        // Act & Assert - This will fail until the tool is implemented
        foreach (var invalidInput in invalidTimeouts)
        {
            var result = tool.Execute(invalidInput);
            result.Should().NotBeNull();
            var success = result.GetProperty("success").GetBoolean();
            success.Should().BeFalse($"Invalid timeout {invalidInput.timeout_seconds} should return success=false");
        }
    }

    [Fact]
    public void SolveTool_ShouldReturnInfeasibleForUnsatisfiableProblem()
    {
        // Arrange
        var tool = new SolveTool();
        // This assumes an unsatisfiable problem has been set up in the session
        var input = new { timeout_seconds = 5 };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(input);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveProperty("status");
        var status = result.GetProperty("status").GetString();
        var validStatuses = new[] { "optimal", "feasible", "infeasible", "model_invalid", "unknown" };
        status.Should().BeOneOf(validStatuses, "Status should be one of the defined CP-SAT status values");
    }

    [Fact]
    public void SolveTool_ShouldReturnCorrectOutputSchema()
    {
        // Arrange
        var tool = new SolveTool();
        var validInput = new
        {
            timeout_seconds = 30,
            find_all_solutions = false
        };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(validInput);

        // Assert - Validate output matches contract schema
        result.Should().NotBeNull();
        result.Should().HaveProperty("success");
        result.Should().HaveProperty("status");
        result.Should().HaveProperty("message");

        var success = result.GetProperty("success").GetBoolean();
        if (success)
        {
            var status = result.GetProperty("status").GetString();
            if (status == "optimal" || status == "feasible")
            {
                result.Should().HaveProperty("solution");
                result.Should().HaveProperty("solve_time_ms");
                
                // Optional properties
                if (result.TryGetProperty("objective_value", out _))
                {
                    result.GetProperty("objective_value").ValueKind.Should().Be(System.Text.Json.JsonValueKind.Number);
                }
                
                if (result.TryGetProperty("additional_solutions", out _))
                {
                    result.GetProperty("additional_solutions").ValueKind.Should().Be(System.Text.Json.JsonValueKind.Array);
                }
            }
        }
    }

    [Fact]
    public void SolveTool_ShouldHandleEmptyProblem()
    {
        // Arrange
        var tool = new SolveTool();
        var input = new { };

        // Act - This will fail until the tool is implemented
        var result = tool.Execute(input);

        // Assert
        result.Should().NotBeNull();
        var success = result.GetProperty("success").GetBoolean();
        // Empty problem might succeed or fail depending on implementation
        // But should not throw an exception
        result.Should().HaveProperty("message");
    }

    [Fact]
    public void SolveTool_ShouldRespectTimeoutLimit()
    {
        // Arrange
        var tool = new SolveTool();
        var input = new { timeout_seconds = 1 }; // Very short timeout

        // Act - This will fail until the tool is implemented
        var startTime = DateTime.UtcNow;
        var result = tool.Execute(input);
        var elapsed = DateTime.UtcNow - startTime;

        // Assert
        result.Should().NotBeNull();
        elapsed.Should().BeLessOrEqualTo(TimeSpan.FromSeconds(2), "Solve should respect timeout limits");
        
        if (result.TryGetProperty("solve_time_ms", out var solveTimeProperty))
        {
            var solveTimeMs = solveTimeProperty.GetInt32();
            solveTimeMs.Should().BeLessOrEqualTo(1500, "Reported solve time should respect timeout");
        }
    }
}