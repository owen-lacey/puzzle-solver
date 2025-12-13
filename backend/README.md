# MCP Integer Constraint Solver Server

A Model Context Protocol (MCP) server that provides integer constraint solving capabilities using Google OR-Tools CP-SAT solver. This server allows AI models and other clients to solve constraint satisfaction and optimization problems through a simple MCP interface.

## Features

- **Integer Variable Constraints**: Define variables with lower and upper bounds
- **Multiple Constraint Types**: Support for linear equality, all-different, and more
- **Optimization**: Minimize or maximize objective functions
- **Session Management**: Multi-client support with isolated problem states
- **MCP Protocol**: Standard Model Context Protocol for AI integration
- **High Performance**: Handles 100+ variable problems within 1-minute timeout

## Prerequisites

- .NET 8.0 SDK or later
- Google OR-Tools (automatically installed via NuGet)
- MCP C# SDK (automatically installed via NuGet)

## Installation

### 1. Clone the repository

```bash
git clone <repository-url>
cd puzzle-solver/backend
```

### 2. Restore NuGet packages

```bash
dotnet restore
```

### 3. Build the solution

```bash
dotnet build
```

### 4. Run the server

```bash
cd src/ConstraintSolver.McpServer
dotnet run
```

## Project Structure

```
backend/
├── src/
│   └── ConstraintSolver.McpServer/
│       ├── Models/              # Domain models
│       │   ├── Variable.cs
│       │   ├── Constraint.cs
│       │   ├── Problem.cs
│       │   ├── Objective.cs
│       │   └── Solution.cs
│       ├── Services/            # Core services
│       │   ├── IConstraintSolver.cs
│       │   ├── OrToolsSolver.cs
│       │   └── SessionManager.cs
│       ├── Tools/               # MCP tools
│       │   ├── AddVariableTool.cs
│       │   ├── AddConstraintTool.cs
│       │   ├── AddObjectiveTool.cs
│       │   ├── SolveTool.cs
│       │   ├── ResetTool.cs
│       │   └── StatusTool.cs
│       ├── McpServer.cs         # Main MCP server
│       └── Program.cs           # Entry point
└── tests/
    ├── ConstraintSolver.Tests/           # Unit tests
    └── ConstraintSolver.IntegrationTests/ # Integration tests
```

## Usage

### MCP Tools

The server exposes the following MCP tools:

#### 1. add_variable

Add an integer variable to the problem.

**Parameters:**
- `sessionId` (string): Unique session identifier
- `name` (string): Variable name
- `lowerBound` (int): Minimum value
- `upperBound` (int): Maximum value

**Example:**
```json
{
  "sessionId": "client1",
  "name": "x",
  "lowerBound": 0,
  "upperBound": 10
}
```

#### 2. add_constraint

Add a constraint to the problem.

**Parameters:**
- `sessionId` (string): Unique session identifier
- `type` (string): Constraint type (e.g., "LinearEquality", "AllDifferent")
- `expression` (string): Constraint expression
- `variables` (string[]): Array of variable names involved

**Example:**
```json
{
  "sessionId": "client1",
  "type": "LinearEquality",
  "expression": "x + y = 10",
  "variables": ["x", "y"]
}
```

#### 3. add_objective

Add an optimization objective.

**Parameters:**
- `sessionId` (string): Unique session identifier
- `expression` (string): Objective function expression
- `minimize` (bool): true to minimize, false to maximize

**Example:**
```json
{
  "sessionId": "client1",
  "expression": "2*x + 3*y",
  "minimize": true
}
```

#### 4. solve

Solve the constraint problem.

**Parameters:**
- `sessionId` (string): Unique session identifier

**Returns:**
- `assignments` (dict): Variable name to value mappings
- `isSolved` (bool): Whether a solution was found
- `isOptimal` (bool): Whether the solution is optimal
- `objectiveValue` (int?): Value of objective function
- `status` (string): Solution status

**Example:**
```json
{
  "sessionId": "client1"
}
```

#### 5. reset_problem

Reset the problem state for a session.

**Parameters:**
- `sessionId` (string): Unique session identifier

#### 6. get_problem_status

Get the current problem status.

**Parameters:**
- `sessionId` (string): Unique session identifier

**Returns:**
- `status` (string): Current solution status

## Examples

### Example 1: Linear Equality Problem

Solve: x + y = 10, where x, y ∈ [0, 10]

```csharp
// Add variables
server.AddVariable("session1", "x", 0, 10);
server.AddVariable("session1", "y", 0, 10);

// Add constraint
server.AddConstraint("session1", "LinearEquality", "x + y = 10", new[] { "x", "y" });

// Solve
var solution = server.Solve("session1");
```

### Example 2: All Different Constraint

Solve: x, y, z are all different, where x, y, z ∈ [0, 2]

```csharp
// Add variables
server.AddVariable("session1", "x", 0, 2);
server.AddVariable("session1", "y", 0, 2);
server.AddVariable("session1", "z", 0, 2);

// Add all-different constraint
server.AddConstraint("session1", "AllDifferent", "all_different", new[] { "x", "y", "z" });

// Solve
var solution = server.Solve("session1");
// Solution: x=0, y=1, z=2 (or any permutation)
```

### Example 3: Optimization Problem

Minimize x + y subject to x + y >= 10, where x, y ∈ [0, 20]

```csharp
// Add variables
server.AddVariable("session1", "x", 0, 20);
server.AddVariable("session1", "y", 0, 20);

// Add constraint
server.AddConstraint("session1", "GreaterThanOrEqual", "x + y >= 10", new[] { "x", "y" });

// Add objective (minimize)
server.AddObjective("session1", "x + y", true);

// Solve
var solution = server.Solve("session1");
// Solution: x=0, y=10 (or x=10, y=0) with objective value = 10
```

### Example 4: Unsatisfiable Problem

Attempt to solve: x = 5 AND x = 10, where x ∈ [0, 20]

```csharp
// Add variable
server.AddVariable("session1", "x", 0, 20);

// Add conflicting constraints
server.AddConstraint("session1", "LinearEquality", "x = 5", new[] { "x" });
server.AddConstraint("session1", "LinearEquality", "x = 10", new[] { "x" });

// Solve
var solution = server.Solve("session1");
// Solution: isSolved=false, status="infeasible"
```

## Testing

### Run Unit Tests

```bash
cd tests/ConstraintSolver.Tests
dotnet test
```

### Run Integration Tests

```bash
cd tests/ConstraintSolver.IntegrationTests
dotnet test
```

### Run All Tests

```bash
cd backend
dotnet test
```

## Performance

The solver is designed to handle large-scale problems efficiently:

- **100+ variables**: Solves within 1-minute timeout
- **Complex constraints**: Multiple constraint types supported
- **Optimization**: Both minimization and maximization objectives
- **Concurrent sessions**: Thread-safe session management for multiple clients

## Architecture

### Dependency Injection

The server uses Microsoft.Extensions.DependencyInjection for service management:

- **Singleton Services**: SessionManager, IConstraintSolver, all MCP tools
- **Logging**: Structured logging with Microsoft.Extensions.Logging
- **Error Handling**: Comprehensive exception handling with detailed logging

### Session Isolation

Each client session is completely isolated:

- Thread-safe session management using ConcurrentDictionary
- Independent problem states per session
- No cross-session interference

### MCP Integration

The server implements the Model Context Protocol:

- Standard MCP tool registration
- JSON-RPC request handling
- Stateful session management

## Contributing

1. Fork the repository
2. Create a feature branch
3. Write tests for new functionality
4. Ensure all tests pass
5. Submit a pull request

## License

[License information to be added]

## Acknowledgments

- Google OR-Tools for the CP-SAT solver
- Model Context Protocol (MCP) community
- .NET Foundation
