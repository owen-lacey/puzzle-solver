using System.Collections.Concurrent;
using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Services;

/// <summary>
/// Manages MCP sessions and solver state per session.
/// </summary>
public class SessionManager
{
    private readonly ConcurrentDictionary<string, Problem> _sessions = new();

    public Problem GetOrCreateSession(string sessionId)
    {
        return _sessions.GetOrAdd(sessionId, _ => new Problem());
    }

    public void ResetSession(string sessionId)
    {
        _sessions[sessionId] = new Problem();
    }

    public void RemoveSession(string sessionId)
    {
        _sessions.TryRemove(sessionId, out _);
    }
}
