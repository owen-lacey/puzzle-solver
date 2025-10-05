
# Implementation Plan: MCP Integer Constraint Solver Server

**Branch**: `001-build-an-mcp` | **Date**: 2025-10-05 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/001-build-an-mcp/spec.md`

## Execution Flow (/plan command scope)
```
1. Load feature spec from Input path
   → If not found: ERROR "No feature spec at {path}"
2. Fill Technical Context (scan for NEEDS CLARIFICATION)
   → Detect Project Type from file system structure or context (web=frontend+backend, mobile=app+api)
   → Set Structure Decision based on project type
3. Fill the Constitution Check section based on the content of the constitution document.
4. Evaluate Constitution Check section below
   → If violations exist: Document in Complexity Tracking
   → If no justification possible: ERROR "Simplify approach first"
   → Update Progress Tracking: Initial Constitution Check
5. Execute Phase 0 → research.md
   → If NEEDS CLARIFICATION remain: ERROR "Resolve unknowns"
6. Execute Phase 1 → contracts, data-model.md, quickstart.md, agent-specific template file (e.g., `CLAUDE.md` for Claude Code, `.github/copilot-instructions.md` for GitHub Copilot, `GEMINI.md` for Gemini CLI, `QWEN.md` for Qwen Code, or `AGENTS.md` for all other agents).
7. Re-evaluate Constitution Check section
   → If new violations: Refactor design, return to Phase 1
   → Update Progress Tracking: Post-Design Constitution Check
8. Plan Phase 2 → Describe task generation approach (DO NOT create tasks.md)
9. STOP - Ready for /tasks command
```

**IMPORTANT**: The /plan command STOPS at step 7. Phases 2-4 are executed by other commands:
- Phase 2: /tasks command creates tasks.md
- Phase 3-4: Implementation execution (manual or via tools)

## Summary
Build an MCP (Model Context Protocol) server that wraps Google OR-Tools CP-SAT constraint solver, allowing clients to define integer variables, add CP-SAT constraints, and solve constraint satisfaction problems. The server will be implemented in C# using the MCP C# SDK and Google.OrTools NuGet package, deployed in a 'backend' directory, with tools for adding variables, constraints, objectives, and solving via CP-SAT engine.

## Technical Context
**Language/Version**: C# .NET 8.0+  
**Primary Dependencies**: MCP C# SDK (https://github.com/modelcontextprotocol/csharp-sdk), Google OR-Tools CP-SAT solver (Google.OrTools NuGet package)  
**Storage**: In-memory session state (no persistence required for MVP)  
**Testing**: xUnit for unit testing, integration tests for MCP protocol compliance  
**Target Platform**: Cross-platform .NET server (Linux, Windows, macOS)
**Project Type**: single - backend MCP server  
**Performance Goals**: Solve constraint problems within 1-minute timeout using CP-SAT, handle multiple concurrent client sessions  
**Constraints**: 1-minute maximum solving timeout per request, MCP protocol compliance, session isolation between clients, CP-SAT solver limitations  
**Scale/Scope**: Single-user development tool, ~10 MCP tools, handle constraint problems with 100s of variables optimized for CP-SAT

**User Requirements Integration**: 
- Backend directory structure
- C# implementation using MCP C# SDK  
- Required tools: add_variable, add_constraint, add_objective, solve
- **Core Engine**: Google OR-Tools CP-SAT solver wrapper (https://developers.google.com/optimization)
- Integer constraint solver functionality via CP-SAT constraint programming

## Constitution Check
*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Agile Experimentation**: ✅ PASS - MCP server is experimental technology, perfect for side project exploration  
**Rapid Iteration**: ✅ PASS - MVP constraint solver with in-memory storage enables quick prototyping  
**Working Solutions First**: ✅ PASS - Focus on basic constraint solving before optimization, simple MCP protocol implementation  
**Spec-Driven Development**: ✅ PASS - Clear specification exists with defined functional requirements  
**Progressive Enhancement**: ✅ PASS - Start with basic variable/constraint definition, add advanced solver features incrementally

**Technology Choices**: ✅ PASS - C# with established MCP SDK prioritizes developer productivity, OR-Tools/Z3 are proven constraint solvers  
**Quality Standards**: ✅ PASS - Testing focused on MCP protocol compliance and constraint solver accuracy, minimal documentation needs  
**Development Velocity**: ✅ PASS - Single backend service, no complex architecture, established patterns for MCP servers

## Project Structure

### Documentation (this feature)
```
specs/[###-feature]/
├── plan.md              # This file (/plan command output)
├── research.md          # Phase 0 output (/plan command)
├── data-model.md        # Phase 1 output (/plan command)
├── quickstart.md        # Phase 1 output (/plan command)
├── contracts/           # Phase 1 output (/plan command)
└── tasks.md             # Phase 2 output (/tasks command - NOT created by /plan)
```

### Source Code (repository root)
```
backend/
├── src/
│   ├── ConstraintSolver.McpServer/         # Main MCP server project
│   │   ├── Program.cs                      # Entry point
│   │   ├── McpConstraintServer.cs          # MCP protocol implementation
│   │   ├── Models/                         # Domain models
│   │   │   ├── Variable.cs
│   │   │   ├── Constraint.cs
│   │   │   ├── Problem.cs
│   │   │   └── Solution.cs
│   │   ├── Services/                       # Core services
│   │   │   ├── IConstraintSolver.cs
│   │   │   ├── OrToolsSolver.cs            # OR-Tools implementation
│   │   │   └── SessionManager.cs           # Multi-client session handling
│   │   └── Tools/                          # MCP tool implementations
│   │       ├── AddVariableTool.cs
│   │       ├── AddConstraintTool.cs
│   │       ├── AddObjectiveTool.cs
│   │       └── SolveTool.cs
└── tests/
    ├── ConstraintSolver.Tests/             # Unit tests
    │   ├── Models/
    │   ├── Services/
    │   └── Tools/
    └── ConstraintSolver.IntegrationTests/  # MCP protocol tests
        ├── McpProtocolTests.cs
        └── SolverIntegrationTests.cs
```

**Structure Decision**: Backend-only structure as requested by user. Single C# solution with main server project and comprehensive test coverage. MCP server runs as standalone process, clients connect via stdio/transport protocol.

## Phase 0: Outline & Research
1. **Extract unknowns from Technical Context** above:
   - For each NEEDS CLARIFICATION → research task
   - For each dependency → best practices task
   - For each integration → patterns task

2. **Generate and dispatch research agents**:
   ```
   For each unknown in Technical Context:
     Task: "Research {unknown} for {feature context}"
   For each technology choice:
     Task: "Find best practices for {tech} in {domain}"
   ```

3. **Consolidate findings** in `research.md` using format:
   - Decision: [what was chosen]
   - Rationale: [why chosen]
   - Alternatives considered: [what else evaluated]

**Output**: research.md with all NEEDS CLARIFICATION resolved

## Phase 1: Design & Contracts
*Prerequisites: research.md complete*

1. **Extract entities from feature spec** → `data-model.md`:
   - Entity name, fields, relationships
   - Validation rules from requirements
   - State transitions if applicable

2. **Generate API contracts** from functional requirements:
   - For each user action → endpoint
   - Use standard REST/GraphQL patterns
   - Output OpenAPI/GraphQL schema to `/contracts/`

3. **Generate contract tests** from contracts:
   - One test file per endpoint
   - Assert request/response schemas
   - Tests must fail (no implementation yet)

4. **Extract test scenarios** from user stories:
   - Each story → integration test scenario
   - Quickstart test = story validation steps

5. **Update agent file incrementally** (O(1) operation):
   - Run `.specify/scripts/bash/update-agent-context.sh copilot`
     **IMPORTANT**: Execute it exactly as specified above. Do not add or remove any arguments.
   - If exists: Add only NEW tech from current plan
   - Preserve manual additions between markers
   - Update recent changes (keep last 3)
   - Keep under 150 lines for token efficiency
   - Output to repository root

**Output**: data-model.md, /contracts/*, failing tests, quickstart.md, agent-specific file

## Phase 2: Task Planning Approach
*This section describes what the /tasks command will do - DO NOT execute during /plan*

**Task Generation Strategy**:
- Load `.specify/templates/tasks-template.md` as base
- Generate tasks from Phase 1 design docs (contracts, data model, quickstart)
- Each MCP tool contract → tool implementation task + tool test task [P]
- Each data model entity → model class creation task [P]
- Core services → solver service + session manager tasks
- Integration tests → MCP protocol compliance tests
- Project setup → .csproj, dependencies, program entry point

**MCP-Specific Task Categories**:
1. **Project Structure**: Backend directory, C# solution, project files
2. **Dependencies**: MCP C# SDK, Google OR-Tools NuGet packages  
3. **Data Models**: Variable, Constraint, Problem, Solution entities
4. **Core Services**: IConstraintSolver interface, OrToolsSolver implementation, SessionManager
5. **MCP Tools**: AddVariableTool, AddConstraintTool, AddObjectiveTool, SolveTool, ResetTool, StatusTool
6. **MCP Server**: McpConstraintServer class, Program.cs entry point
7. **Testing**: Unit tests for each tool, integration tests for MCP protocol, solver validation tests

**Ordering Strategy**:
- TDD order: Test contracts before implementation
- Dependency order: Models → Services → Tools → Server → Integration
- Mark [P] for parallel execution (independent model classes, tool implementations)
- Sequential: Core services must be implemented before tools that depend on them

**Estimated Output**: 35-40 numbered, ordered tasks in tasks.md covering full MCP server implementation

**Key Dependencies Identified**:
- OR-Tools native library setup for cross-platform deployment
- MCP C# SDK integration patterns and server lifecycle
- Session isolation for concurrent client support
- Constraint solver timeout and error handling

**IMPORTANT**: This phase is executed by the /tasks command, NOT by /plan

## Phase 3+: Future Implementation
*These phases are beyond the scope of the /plan command*

**Phase 3**: Task execution (/tasks command creates tasks.md)  
**Phase 4**: Implementation (execute tasks.md following constitutional principles)  
**Phase 5**: Validation (run tests, execute quickstart.md, performance validation)

## Complexity Tracking
*Fill ONLY if Constitution Check has violations that must be justified*

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| [e.g., 4th project] | [current need] | [why 3 projects insufficient] |
| [e.g., Repository pattern] | [specific problem] | [why direct DB access insufficient] |


## Progress Tracking
*This checklist is updated during execution flow*

**Phase Status**:
- [x] Phase 0: Research complete (/plan command) - research.md created with MCP SDK and OR-Tools analysis
- [x] Phase 1: Design complete (/plan command) - data-model.md, contracts/, quickstart.md, agent file created
- [x] Phase 2: Task planning complete (/plan command - describe approach only) - MCP-specific task strategy documented
- [x] Phase 3: Tasks generated (/tasks command) - tasks.md created with 43 dependency-ordered tasks
- [ ] Phase 4: Implementation complete
- [ ] Phase 5: Validation passed

**Gate Status**:
- [x] Initial Constitution Check: PASS - All principles align with MCP server approach
- [x] Post-Design Constitution Check: PASS - Single backend service maintains simplicity
- [x] All NEEDS CLARIFICATION resolved - C# .NET 8.0, MCP SDK, OR-Tools, backend structure specified
- [x] Complexity deviations documented - No constitutional violations identified

---
*Based on Constitution v2.1.1 - See `/memory/constitution.md`*
