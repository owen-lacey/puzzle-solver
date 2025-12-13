using ConstraintSolver.McpServer.Models;
using ConstraintSolver.McpServer.Services;
using Xunit;
using System.Diagnostics;

namespace ConstraintSolver.Tests.Services;

/// <summary>
/// Performance validation tests for 100+ variable problems.
/// Validates 1-minute timeout compliance.
/// </summary>
public class PerformanceTests
{
    private const int TimeoutMilliseconds = 60000; // 1 minute

    [Fact]
    public void Solve_ShouldCompleteWithin1Minute_For100Variables()
    {
        // Arrange
        var solver = new OrToolsSolver();
        var problem = new Problem();

        // Create 100 variables
        for (int i = 0; i < 100; i++)
        {
            problem.Variables.Add(new Variable($"x{i}", 0, 100));
        }

        // Act
        var stopwatch = Stopwatch.StartNew();
        var solution = solver.Solve(problem);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
            $"Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
        Assert.NotNull(solution);
    }

    [Fact]
    public void Solve_ShouldCompleteWithin1Minute_For100VariablesWithConstraints()
    {
        // Arrange
        var solver = new OrToolsSolver();
        var problem = new Problem();

        // Create 100 variables
        for (int i = 0; i < 100; i++)
        {
            problem.Variables.Add(new Variable($"x{i}", 0, 100));
        }

        // Add constraints between adjacent variables
        for (int i = 0; i < 99; i++)
        {
            problem.Constraints.Add(new Constraint(
                "LessThan",
                $"x{i} < x{i + 1}",
                new[] { $"x{i}", $"x{i + 1}" }
            ));
        }

        // Act
        var stopwatch = Stopwatch.StartNew();
        var solution = solver.Solve(problem);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
            $"Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
        Assert.NotNull(solution);
    }

    [Fact]
    public void Solve_ShouldCompleteWithin1Minute_For100VariablesWithObjective()
    {
        // Arrange
        var solver = new OrToolsSolver();
        var problem = new Problem();

        // Create 100 variables
        for (int i = 0; i < 100; i++)
        {
            problem.Variables.Add(new Variable($"x{i}", 0, 100));
        }

        // Add optimization objective
        var objectiveExpression = string.Join(" + ", Enumerable.Range(0, 100).Select(i => $"x{i}"));
        problem.Objective = new Objective(objectiveExpression, true);

        // Act
        var stopwatch = Stopwatch.StartNew();
        var solution = solver.Solve(problem);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
            $"Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
        Assert.NotNull(solution);
    }

    [Fact]
    public void Solve_ShouldCompleteWithin1Minute_For200Variables()
    {
        // Arrange
        var solver = new OrToolsSolver();
        var problem = new Problem();

        // Create 200 variables
        for (int i = 0; i < 200; i++)
        {
            problem.Variables.Add(new Variable($"x{i}", 0, 100));
        }

        // Act
        var stopwatch = Stopwatch.StartNew();
        var solution = solver.Solve(problem);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
            $"Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
        Assert.NotNull(solution);
    }

    [Fact]
    public void Solve_ShouldCompleteWithin1Minute_ForAllDifferentWith100Variables()
    {
        // Arrange
        var solver = new OrToolsSolver();
        var problem = new Problem();

        // Create 100 variables
        var variableNames = new string[100];
        for (int i = 0; i < 100; i++)
        {
            variableNames[i] = $"x{i}";
            problem.Variables.Add(new Variable(variableNames[i], 0, 199));
        }

        // Add AllDifferent constraint
        problem.Constraints.Add(new Constraint(
            "AllDifferent",
            "all_different",
            variableNames
        ));

        // Act
        var stopwatch = Stopwatch.StartNew();
        var solution = solver.Solve(problem);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
            $"Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
        Assert.NotNull(solution);
    }

    [Fact]
    public void SessionManager_ShouldHandleConcurrent100Sessions()
    {
        // Arrange
        var manager = new SessionManager();
        var tasks = new List<Task>();

        // Act
        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < 100; i++)
        {
            var sessionId = $"session{i}";
            tasks.Add(Task.Run(() =>
            {
                var problem = manager.GetOrCreateSession(sessionId);
                for (int j = 0; j < 10; j++)
                {
                    problem.Variables.Add(new Variable($"x{j}", 0, 10));
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < 5000,
            $"Session creation took {stopwatch.ElapsedMilliseconds}ms, expected < 5000ms");

        // Verify all sessions were created correctly
        for (int i = 0; i < 100; i++)
        {
            var problem = manager.GetOrCreateSession($"session{i}");
            Assert.Equal(10, problem.Variables.Count);
        }
    }

    [Fact]
    public void Solve_ShouldCompleteWithin1Minute_ForComplexProblemWith150Variables()
    {
        // Arrange
        var solver = new OrToolsSolver();
        var problem = new Problem();

        // Create 150 variables
        for (int i = 0; i < 150; i++)
        {
            problem.Variables.Add(new Variable($"x{i}", 0, 1000));
        }

        // Add multiple types of constraints
        for (int i = 0; i < 50; i++)
        {
            // Linear equality constraints
            problem.Constraints.Add(new Constraint(
                "LinearEquality",
                $"x{i} + x{i + 50} + x{i + 100} = 100",
                new[] { $"x{i}", $"x{i + 50}", $"x{i + 100}" }
            ));
        }

        // Add optimization objective
        problem.Objective = new Objective("x0 + x1 + x2", true);

        // Act
        var stopwatch = Stopwatch.StartNew();
        var solution = solver.Solve(problem);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
            $"Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
        Assert.NotNull(solution);
    }

    [Fact]
    public void MultipleConsecutiveSolves_ShouldEachCompleteWithin1Minute()
    {
        // Arrange
        var solver = new OrToolsSolver();

        // Act & Assert - Run 5 consecutive solves
        for (int run = 0; run < 5; run++)
        {
            var problem = new Problem();

            for (int i = 0; i < 100; i++)
            {
                problem.Variables.Add(new Variable($"x{i}", 0, 100));
            }

            var stopwatch = Stopwatch.StartNew();
            var solution = solver.Solve(problem);
            stopwatch.Stop();

            Assert.True(stopwatch.ElapsedMilliseconds < TimeoutMilliseconds,
                $"Run {run + 1}: Solver took {stopwatch.ElapsedMilliseconds}ms, expected < {TimeoutMilliseconds}ms");
            Assert.NotNull(solution);
        }
    }
}
