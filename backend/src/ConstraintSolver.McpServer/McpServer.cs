using ConstraintSolver.McpServer.Models;
using ConstraintSolver.McpServer.Services;
using ConstraintSolver.McpServer.Tools;
using Microsoft.Extensions.Logging;

namespace ConstraintSolver.McpServer;

/// <summary>
/// Main MCP server class. Handles tool dispatch and session management.
/// </summary>
public class McpServer
{
    private readonly SessionManager _sessionManager;
    private readonly ILogger<McpServer> _logger;

    // All MCP tools injected via DI
    private readonly AddVariableTool _addVariableTool;
    private readonly AddConstraintTool _addConstraintTool;
    private readonly AddObjectiveTool _addObjectiveTool;
    private readonly SolveTool _solveTool;
    private readonly ResetTool _resetTool;
    private readonly StatusTool _statusTool;

    public McpServer(
        SessionManager sessionManager,
        ILogger<McpServer> logger,
        AddVariableTool addVariableTool,
        AddConstraintTool addConstraintTool,
        AddObjectiveTool addObjectiveTool,
        SolveTool solveTool,
        ResetTool resetTool,
        StatusTool statusTool)
    {
        _sessionManager = sessionManager ?? throw new ArgumentNullException(nameof(sessionManager));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _addVariableTool = addVariableTool ?? throw new ArgumentNullException(nameof(addVariableTool));
        _addConstraintTool = addConstraintTool ?? throw new ArgumentNullException(nameof(addConstraintTool));
        _addObjectiveTool = addObjectiveTool ?? throw new ArgumentNullException(nameof(addObjectiveTool));
        _solveTool = solveTool ?? throw new ArgumentNullException(nameof(solveTool));
        _resetTool = resetTool ?? throw new ArgumentNullException(nameof(resetTool));
        _statusTool = statusTool ?? throw new ArgumentNullException(nameof(statusTool));
    }

    /// <summary>
    /// Add a variable to the problem for the specified session.
    /// </summary>
    public void AddVariable(string sessionId, string name, int lowerBound, int upperBound)
    {
        try
        {
            var problem = _sessionManager.GetOrCreateSession(sessionId);
            _addVariableTool.Execute(problem, name, lowerBound, upperBound);
            _logger.LogInformation("Variable {VariableName} added to session {SessionId}", name, sessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add variable {VariableName} to session {SessionId}", name, sessionId);
            throw;
        }
    }

    /// <summary>
    /// Add a constraint to the problem for the specified session.
    /// </summary>
    public void AddConstraint(string sessionId, string type, string expression, string[] variables)
    {
        try
        {
            var problem = _sessionManager.GetOrCreateSession(sessionId);
            _addConstraintTool.Execute(problem, type, expression, variables);
            _logger.LogInformation("Constraint of type {ConstraintType} added to session {SessionId}", type, sessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add constraint to session {SessionId}", sessionId);
            throw;
        }
    }

    /// <summary>
    /// Add an objective to the problem for the specified session.
    /// </summary>
    public void AddObjective(string sessionId, string expression, bool minimize)
    {
        try
        {
            var problem = _sessionManager.GetOrCreateSession(sessionId);
            _addObjectiveTool.Execute(problem, expression, minimize);
            _logger.LogInformation("Objective added to session {SessionId} (minimize: {Minimize})", sessionId, minimize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add objective to session {SessionId}", sessionId);
            throw;
        }
    }

    /// <summary>
    /// Solve the problem for the specified session.
    /// </summary>
    public Solution Solve(string sessionId)
    {
        try
        {
            var problem = _sessionManager.GetOrCreateSession(sessionId);
            _logger.LogInformation("Starting solve for session {SessionId}", sessionId);
            var solution = _solveTool.Execute(problem);
            _logger.LogInformation("Solve completed for session {SessionId} with status {Status}", sessionId, solution.Status);
            return solution;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to solve problem for session {SessionId}", sessionId);
            throw;
        }
    }

    /// <summary>
    /// Reset the problem for the specified session.
    /// </summary>
    public void ResetProblem(string sessionId)
    {
        try
        {
            var problem = _sessionManager.GetOrCreateSession(sessionId);
            _resetTool.Execute(problem);
            _logger.LogInformation("Problem reset for session {SessionId}", sessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to reset problem for session {SessionId}", sessionId);
            throw;
        }
    }

    /// <summary>
    /// Get the problem status for the specified session.
    /// </summary>
    public string GetProblemStatus(string sessionId)
    {
        try
        {
            var problem = _sessionManager.GetOrCreateSession(sessionId);
            var solution = problem.Solution;
            if (solution == null)
            {
                _logger.LogInformation("No solution available for session {SessionId}", sessionId);
                return "No solution available";
            }

            var status = _statusTool.Execute(solution);
            _logger.LogInformation("Status retrieved for session {SessionId}: {Status}", sessionId, status);
            return status;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get problem status for session {SessionId}", sessionId);
            throw;
        }
    }
}
