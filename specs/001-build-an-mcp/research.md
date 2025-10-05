# Research: MCP Integer Constraint Solver Server

## Technology Research

### MCP C# SDK Analysis
**Decision**: Use official MCP C# SDK from https://github.com/modelcontextprotocol/csharp-sdk  
**Rationale**: 
- Official SDK ensures protocol compliance and future compatibility
- Provides established patterns for tool registration and client communication
- Handles low-level MCP protocol details (JSON-RPC, stdio transport)
- Active development and community support

**Key Features Identified**:
- `McpServer` base class for server implementation
- Tool registration system via attributes or fluent API
- Built-in serialization for MCP protocol messages
- Support for multiple transport mechanisms (stdio, HTTP)
- Error handling and validation patterns

**Alternatives Considered**: 
- Custom MCP protocol implementation: Rejected due to complexity and maintenance burden
- Python MCP SDK with interop: Rejected due to deployment complexity

### Constraint Solving Library Research
**Decision**: Use Google OR-Tools CP-SAT solver (Google.OrTools NuGet package)  
**Rationale**:
- CP-SAT is Google's flagship constraint programming solver, specifically designed for integer constraint satisfaction
- State-of-the-art performance for constraint programming problems
- Optimized for the exact use case: integer variables with constraints
- Excellent C# bindings with comprehensive API coverage
- Free, open-source with Apache 2.0 license
- Extensive documentation at https://developers.google.com/optimization

**CP-SAT Specific Capabilities**:
- Integer variables with domain specification via `NewIntVar(min, max, name)`
- Rich constraint types: `AddEquality`, `AddAllDifferent`, `AddLinearConstraint`, `AddBoolOr`, `AddBoolAnd`
- Built-in objective functions with `Minimize`/`Maximize`
- Solver parameters including timeout via `max_time_in_seconds`
- Solution enumeration and optimization
- Advanced constraints: cumulative, circuit, reservoir

**CP-SAT API Pattern**:
```csharp
var model = new CpModel();
var solver = new CpSolver();
var x = model.NewIntVar(0, 10, "x");
model.Add(x >= 5);
var status = solver.Solve(model);
```

**Alternatives Considered**:
- OR-Tools Linear Programming: Limited to linear constraints, not suitable for general CSP
- Microsoft Z3: More complex API, theorem prover overkill for constraint satisfaction
- Custom constraint solver: CP-SAT provides production-ready, optimized solution

### MCP Server Architecture Patterns
**Decision**: Session-based architecture with in-memory state management  
**Rationale**:
- MCP protocol is session-oriented (one client per server instance typically)
- In-memory storage sufficient for development/prototyping use cases
- Simplifies concurrent access patterns and state management
- Aligns with constitution principle of "working solutions first"

**Key Patterns**:
- Tool implementations as separate classes (AddVariableTool, SolveTool, etc.)
- Service layer abstraction (IConstraintSolver interface)
- Session manager for multi-client support if needed
- Dependency injection for testability

### Error Handling and Validation Strategy
**Decision**: Layered validation with MCP-compliant error responses  
**Rationale**:
- Input validation at tool level (parameter checking)
- Business logic validation at service level (constraint references)
- MCP protocol error codes for client communication
- Detailed error messages for developer experience

**Validation Requirements**:
- Variable name uniqueness within session
- Constraint references to existing variables only
- Solver timeout handling (1-minute limit)
- Unsatisfiable problem detection and reporting

## Integration Patterns

### MCP Tool Design
Each CP-SAT operation maps to an MCP tool:

1. **AddVariableTool**: Wraps `model.NewIntVar(min, max, name)` for variable definition
2. **AddConstraintTool**: Wraps CP-SAT constraint methods (`model.Add()`, `model.AddAllDifferent()`, etc.)
3. **AddObjectiveTool**: Wraps `model.Minimize()`/`model.Maximize()` for optimization
4. **SolveTool**: Wraps `solver.Solve(model)` with timeout and status handling

### CP-SAT Integration Pattern
```csharp
// Session maintains CpModel instance
var model = new CpModel();
var solver = new CpSolver();

// Variables map to CP-SAT IntVar
var variables = new Dictionary<string, IntVar>();
variables["x"] = model.NewIntVar(0, 10, "x");

// Constraints use CP-SAT constraint API
model.Add(variables["x"] >= 5);
model.AddAllDifferent(variables.Values);

// Solving with timeout
solver.StringParameters = $"max_time_in_seconds:{timeoutSeconds}";
var status = solver.Solve(model);
```

### Protocol Flow
1. Client connects to MCP server via stdio transport
2. Client calls add_variable tools → creates CP-SAT IntVar instances
3. Client calls add_constraint tools → invokes CP-SAT constraint methods
4. Optional: Client calls add_objective → sets CP-SAT objective function
5. Client calls solve tool → executes CP-SAT solver with timeout
6. Server returns CP-SAT solution values or solver status (INFEASIBLE, TIMEOUT, etc.)

### Testing Strategy
- **Unit Tests**: Individual tool validation, constraint logic, OR-Tools integration
- **Integration Tests**: Full MCP protocol compliance, end-to-end solver workflows
- **Contract Tests**: Tool input/output schema validation
- **Performance Tests**: Solver timeout behavior, large problem handling

## Risk Mitigation

### Known Limitations
- OR-Tools C# bindings require native library distribution
- MCP C# SDK may have limited documentation (relatively new)
- Constraint solver performance depends on problem complexity

### Mitigation Strategies
- Include OR-Tools native dependencies in deployment package
- Use OR-Tools documentation and examples for constraint modeling patterns
- Implement solver timeout mechanisms as specified (1-minute limit)
- Start with simple constraint types, expand incrementally

## Next Phase Prerequisites
All technical unknowns resolved. Ready for Phase 1 design and contracts generation.