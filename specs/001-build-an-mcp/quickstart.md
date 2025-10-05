# Quickstart: MCP Integer Constraint Solver

## Prerequisites
- .NET 8.0 SDK or later
- MCP-compatible client (Claude Desktop, VS Code with MCP extension, etc.)

## Installation & Setup

1. **Clone and build the server**:
   ```bash
   cd backend
   dotnet build
   ```

2. **Configure MCP client to connect to the server**:
   ```json
   {
     "mcpServers": {
       "constraint-solver": {
         "command": "dotnet",
         "args": ["run", "--project", "./backend/src/ConstraintSolver.McpServer"],
         "cwd": "/path/to/puzzle-solver"
       }
     }
   }
   ```

## Basic Usage Examples

### Example 1: Simple Linear Equality Problem
Solve: x + y = 10, x ∈ [1,5], y ∈ [3,8] using CP-SAT linear constraints

```
# Define variables
add_variable(name="x", min_value=1, max_value=5)
add_variable(name="y", min_value=3, max_value=8)

# Add constraint: x + y = 10 (CP-SAT linear constraint)
add_constraint(type="linear_equal", variables=["x", "y"], coefficients=[1, 1], value=10)

# Solve with CP-SAT
solve()
# Expected result: {"x": 2, "y": 8} or {"x": 3, "y": 7}, etc.
```

### Example 2: All-Different Constraint
Solve: Three variables all have different values in range [1,3]

```
# Define variables
add_variable(name="a", min_value=1, max_value=3)
add_variable(name="b", min_value=1, max_value=3)  
add_variable(name="c", min_value=1, max_value=3)

# All different constraint
add_constraint(type="all_different", variables=["a", "b", "c"])

# Solve
solve()
# Expected result: {"a": 1, "b": 2, "c": 3} (or any permutation)
```

### Example 3: CP-SAT Optimization Problem
Minimize 2x + 3y subject to x + y ≥ 5, x ∈ [0,10], y ∈ [0,10]

```
# Define variables
add_variable(name="x", min_value=0, max_value=10)
add_variable(name="y", min_value=0, max_value=10)

# Add constraint: x + y >= 5 (CP-SAT linear constraint)
add_constraint(type="linear_greater_equal", variables=["x", "y"], coefficients=[1, 1], value=5)

# Set objective: minimize 2x + 3y (CP-SAT objective)
add_objective(type="minimize", variables=["x", "y"], coefficients=[2, 3])

# Solve with CP-SAT optimizer
solve()
# Expected result: {"x": 5, "y": 0} with objective_value = 10
```

### Example 4: Unsatisfiable Problem (CP-SAT Infeasible Detection)
Create contradictory constraints to test CP-SAT's infeasibility detection

```
# Define variable
add_variable(name="z", min_value=1, max_value=5)

# Add contradictory constraints (z <= 2 AND z >= 4)
add_constraint(type="linear_less_equal", variables=["z"], coefficients=[1], value=2)
add_constraint(type="linear_greater_equal", variables=["z"], coefficients=[1], value=4)

# Solve with CP-SAT
solve()
# Expected result: status="infeasible", no solution (CP-SAT detects contradiction)
```

## Tool Reference

### Adding Variables
- **Purpose**: Define integer decision variables with domains
- **Required**: name, min_value, max_value
- **Constraints**: Variable names must be unique within session

### Adding Constraints (CP-SAT Constraint Types)
- **Supported Types**:
  - `linear_equal`: Linear expression = constant (e.g., 2x + 3y = 10)
  - `linear_less_equal`: Linear expression ≤ constant
  - `linear_greater_equal`: Linear expression ≥ constant
  - `all_different`: All variables have different values (CP-SAT AllDifferent)
  - `bool_or`: At least one constraint true (CP-SAT BoolOr)
  - And more (see contracts/mcp-tools.md for complete CP-SAT constraint list)

### Setting Objectives
- **Types**: minimize, maximize
- **Format**: Linear combination of variables with coefficients
- **Optional**: Constraint satisfaction problems don't require objectives

### Solving Problems (CP-SAT Solver)
- **Timeout**: Maximum 60 seconds per CP-SAT solve operation
- **Results**: Variable assignments (long integers), objective value, solve time
- **CP-SAT Status**: optimal, feasible, infeasible, model_invalid, unknown (timeout)

## Validation & Testing

### Test the Installation
1. Start the MCP server
2. Check connection with `get_problem_status()` (should return empty state)
3. Run Example 1 above to verify basic functionality

### Error Testing
- Try adding constraint with undefined variable (should fail)
- Try solving with no variables defined (should fail)
- Try adding variable with same name twice (should fail)

### Performance Testing
- Create larger problems (50+ variables) to test solver performance
- Verify timeout behavior with complex constraints
- Test concurrent client sessions if applicable

## Common Issues

**Server won't start**: 
- Verify .NET 8.0 SDK is installed
- Check that Google.OrTools NuGet package is properly restored
- Ensure CP-SAT native libraries are available for your platform
- Verify all project dependencies are available

**MCP client can't connect**:
- Verify the command path in MCP configuration
- Check that the server executable runs standalone
- Review client logs for connection errors

**CP-SAT solver returns "unknown" (timeout)**:
- Reduce problem complexity or increase timeout
- Check for constraint conflicts that make the problem harder for CP-SAT
- Consider if the problem is actually unsatisfiable (should return "infeasible")
- Review CP-SAT solver parameters for optimization hints

**Variables not found errors**:
- Ensure variables are defined before adding constraints
- Check variable name spelling and case sensitivity
- Verify session state with `get_problem_status()`

## Next Steps
- Review contracts/mcp-tools.md for complete API documentation
- Explore advanced constraint types and optimization objectives
- Integrate with your MCP client workflow
- Report issues or feature requests via GitHub issues