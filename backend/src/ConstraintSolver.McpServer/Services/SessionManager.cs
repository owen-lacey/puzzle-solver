using System.Collections.Concurrent;
using ConstraintSolver.McpServer.Models;

namespace ConstraintSolver.McpServer.Services;

/// <summary>
/// Manages MCP sessions and solver state per session.
/// </summary>
/// <remarks>
/// This class provides thread-safe session management for multiple concurrent MCP clients.
/// Each session maintains an independent problem state, ensuring complete isolation between clients.
/// Uses <see cref="ConcurrentDictionary{TKey, TValue}"/> for thread-safe operations.
/// </remarks>
public class SessionManager
{
    private readonly ConcurrentDictionary<string, Problem> _sessions = new();

    /// <summary>
    /// Gets an existing session or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="sessionId">The unique identifier for the session.</param>
    /// <returns>The <see cref="Problem"/> associated with the session.</returns>
    /// <remarks>
    /// This method is thread-safe. If multiple threads call this method concurrently with the same sessionId,
    /// only one new Problem will be created and returned to all callers.
    /// </remarks>
    public Problem GetOrCreateSession(string sessionId)
    {
        return _sessions.GetOrAdd(sessionId, _ => new Problem());
    }

    /// <summary>
    /// Resets the session to a new empty problem state.
    /// </summary>
    /// <param name="sessionId">The unique identifier for the session to reset.</param>
    /// <remarks>
    /// This clears all variables, constraints, and objectives for the session.
    /// If the session doesn't exist, it will be created.
    /// </remarks>
    public void ResetSession(string sessionId)
    {
        _sessions[sessionId] = new Problem();
    }

    /// <summary>
    /// Removes the session and its associated problem state.
    /// </summary>
    /// <param name="sessionId">The unique identifier for the session to remove.</param>
    /// <remarks>
    /// This method is safe to call even if the session doesn't exist.
    /// After removal, the session can be recreated with <see cref="GetOrCreateSession"/>.
    /// </remarks>
    public void RemoveSession(string sessionId)
    {
        _sessions.TryRemove(sessionId, out _);
    }
}
