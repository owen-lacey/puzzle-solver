using ConstraintSolver.McpServer.Models;
using ConstraintSolver.McpServer.Services;
using Xunit;

namespace ConstraintSolver.Tests.Services;

/// <summary>
/// Unit tests for SessionManager concurrency and session isolation.
/// </summary>
public class SessionManagerTests
{
    [Fact]
    public void GetOrCreateSession_ShouldCreateNewSession_WhenSessionDoesNotExist()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";

        // Act
        var problem = manager.GetOrCreateSession(sessionId);

        // Assert
        Assert.NotNull(problem);
        Assert.Empty(problem.Variables);
        Assert.Empty(problem.Constraints);
        Assert.Null(problem.Objective);
    }

    [Fact]
    public void GetOrCreateSession_ShouldReturnSameSession_WhenCalledMultipleTimes()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";

        // Act
        var problem1 = manager.GetOrCreateSession(sessionId);
        problem1.Variables.Add(new Variable("x", 0, 10));

        var problem2 = manager.GetOrCreateSession(sessionId);

        // Assert
        Assert.Same(problem1, problem2);
        Assert.Single(problem2.Variables);
    }

    [Fact]
    public void GetOrCreateSession_ShouldIsolateDifferentSessions()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId1 = "session1";
        var sessionId2 = "session2";

        // Act
        var problem1 = manager.GetOrCreateSession(sessionId1);
        var problem2 = manager.GetOrCreateSession(sessionId2);

        problem1.Variables.Add(new Variable("x", 0, 10));
        problem2.Variables.Add(new Variable("y", 0, 20));

        // Assert
        Assert.NotSame(problem1, problem2);
        Assert.Single(problem1.Variables);
        Assert.Single(problem2.Variables);
        Assert.Equal("x", problem1.Variables[0].Name);
        Assert.Equal("y", problem2.Variables[0].Name);
    }

    [Fact]
    public void ResetSession_ShouldCreateNewProblem_ForExistingSession()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";
        var problem1 = manager.GetOrCreateSession(sessionId);
        problem1.Variables.Add(new Variable("x", 0, 10));

        // Act
        manager.ResetSession(sessionId);
        var problem2 = manager.GetOrCreateSession(sessionId);

        // Assert
        Assert.NotSame(problem1, problem2);
        Assert.Empty(problem2.Variables);
    }

    [Fact]
    public void RemoveSession_ShouldDeleteSession()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";
        var problem1 = manager.GetOrCreateSession(sessionId);
        problem1.Variables.Add(new Variable("x", 0, 10));

        // Act
        manager.RemoveSession(sessionId);
        var problem2 = manager.GetOrCreateSession(sessionId);

        // Assert
        Assert.NotSame(problem1, problem2);
        Assert.Empty(problem2.Variables);
    }

    [Fact]
    public void RemoveSession_ShouldNotThrow_WhenSessionDoesNotExist()
    {
        // Arrange
        var manager = new SessionManager();

        // Act & Assert - Should not throw
        manager.RemoveSession("nonexistent");
    }

    [Fact]
    public void ConcurrentGetOrCreate_ShouldMaintainSessionIntegrity()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";
        var tasks = new List<Task<Problem>>();

        // Act - Create 10 concurrent tasks trying to get/create the same session
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Task.Run(() => manager.GetOrCreateSession(sessionId)));
        }

        Task.WaitAll(tasks.ToArray());

        // Assert - All tasks should return the same Problem instance
        var firstProblem = tasks[0].Result;
        Assert.All(tasks, task => Assert.Same(firstProblem, task.Result));
    }

    [Fact]
    public void ConcurrentModifications_ShouldIsolateSessions()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionIds = Enumerable.Range(0, 10).Select(i => $"session{i}").ToArray();
        var tasks = new List<Task>();

        // Act - Concurrently modify different sessions
        foreach (var sessionId in sessionIds)
        {
            tasks.Add(Task.Run(() =>
            {
                var problem = manager.GetOrCreateSession(sessionId);
                problem.Variables.Add(new Variable($"x_{sessionId}", 0, 10));
            }));
        }

        Task.WaitAll(tasks.ToArray());

        // Assert - Each session should have exactly 1 variable
        foreach (var sessionId in sessionIds)
        {
            var problem = manager.GetOrCreateSession(sessionId);
            Assert.Single(problem.Variables);
            Assert.Equal($"x_{sessionId}", problem.Variables[0].Name);
        }
    }

    [Fact]
    public void ConcurrentResetAndAccess_ShouldBeThreadSafe()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";
        var problem = manager.GetOrCreateSession(sessionId);
        var tasks = new List<Task>();
        var exceptions = new List<Exception>();

        // Act - Concurrently reset and access the session
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                try
                {
                    manager.ResetSession(sessionId);
                }
                catch (Exception ex)
                {
                    lock (exceptions)
                    {
                        exceptions.Add(ex);
                    }
                }
            }));

            tasks.Add(Task.Run(() =>
            {
                try
                {
                    var p = manager.GetOrCreateSession(sessionId);
                    p.Variables.Add(new Variable("x", 0, 10));
                }
                catch (Exception ex)
                {
                    lock (exceptions)
                    {
                        exceptions.Add(ex);
                    }
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());

        // Assert - No exceptions should occur
        Assert.Empty(exceptions);
    }

    [Fact]
    public void ConcurrentRemoveAndAccess_ShouldBeThreadSafe()
    {
        // Arrange
        var manager = new SessionManager();
        var sessionId = "session1";
        manager.GetOrCreateSession(sessionId);
        var tasks = new List<Task>();
        var exceptions = new List<Exception>();

        // Act - Concurrently remove and access the session
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                try
                {
                    manager.RemoveSession(sessionId);
                }
                catch (Exception ex)
                {
                    lock (exceptions)
                    {
                        exceptions.Add(ex);
                    }
                }
            }));

            tasks.Add(Task.Run(() =>
            {
                try
                {
                    var p = manager.GetOrCreateSession(sessionId);
                    p.Variables.Add(new Variable("x", 0, 10));
                }
                catch (Exception ex)
                {
                    lock (exceptions)
                    {
                        exceptions.Add(ex);
                    }
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());

        // Assert - No exceptions should occur
        Assert.Empty(exceptions);
    }

    [Fact]
    public void MultipleClients_ShouldHaveIsolatedProblems()
    {
        // Arrange
        var manager = new SessionManager();
        var clientCount = 100;
        var tasks = new List<Task>();

        // Act - Simulate 100 concurrent clients
        for (int i = 0; i < clientCount; i++)
        {
            var clientId = i;
            tasks.Add(Task.Run(() =>
            {
                var sessionId = $"client{clientId}";
                var problem = manager.GetOrCreateSession(sessionId);

                // Each client adds variables equal to their ID
                for (int j = 0; j < clientId % 10; j++)
                {
                    problem.Variables.Add(new Variable($"var{j}", 0, 10));
                }
            }));
        }

        Task.WaitAll(tasks.ToArray());

        // Assert - Verify each client has the correct number of variables
        for (int i = 0; i < clientCount; i++)
        {
            var sessionId = $"client{i}";
            var problem = manager.GetOrCreateSession(sessionId);
            Assert.Equal(i % 10, problem.Variables.Count);
        }
    }

    [Fact]
    public void LongRunningOperations_ShouldNotBlockOtherSessions()
    {
        // Arrange
        var manager = new SessionManager();
        var session1 = "session1";
        var session2 = "session2";
        var problem1Accessed = false;
        var problem2Accessed = false;

        // Act
        var task1 = Task.Run(() =>
        {
            var problem = manager.GetOrCreateSession(session1);
            Thread.Sleep(100); // Simulate long operation
            problem.Variables.Add(new Variable("x", 0, 10));
            problem1Accessed = true;
        });

        var task2 = Task.Run(() =>
        {
            var problem = manager.GetOrCreateSession(session2);
            problem.Variables.Add(new Variable("y", 0, 10));
            problem2Accessed = true;
        });

        Task.WaitAll(task1, task2);

        // Assert
        Assert.True(problem1Accessed);
        Assert.True(problem2Accessed);
        Assert.Single(manager.GetOrCreateSession(session1).Variables);
        Assert.Single(manager.GetOrCreateSession(session2).Variables);
    }
}
