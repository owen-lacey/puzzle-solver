# Tasks: MCP Integer Constraint Solver Server

**Input**: Design documents from `/specs/001-build-an-mcp/`
**Prerequisites**: plan.md (required), research.md, data-model.md, contracts/

## Execution Flow (main)
```
1. Load plan.md from feature directory
   → Extract: C# .NET 8.0+, MCP C# SDK, Google.OrTools, backend structure
2. Load optional design documents:
   → data-model.md: Extract entities → model tasks
   → contracts/: 6 MCP tools → contract test tasks
   → quickstart.md: 4 examples → integration tests
3. Generate tasks by category:
   → Setup: C# solution, NuGet packages, project structure
   → Tests: MCP tool contract tests, integration scenarios
   → Core: models, services, MCP tools implementation
   → Integration: CP-SAT solver, MCP server, session management
   → Polish: unit tests, performance validation, documentation
4. Apply task rules:
   → Different files = mark [P] for parallel
   → Same file = sequential (no [P])
   → Tests before implementation (TDD)
```

## Format: `[ID] [P?] Description`
- **[P]**: Can run in parallel (different files, no dependencies)
- Include exact file paths in descriptions

## Phase 3.1: Project Setup
- [x] T001 Create backend directory structure and C# solution file backend/ConstraintSolver.sln
- [x] T002 Initialize ConstraintSolver.McpServer project with MCP C# SDK and Google.OrTools NuGet packages in backend/src/ConstraintSolver.McpServer/ConstraintSolver.McpServer.csproj
- [x] T003 [P] Create test projects ConstraintSolver.Tests and ConstraintSolver.IntegrationTests in backend/tests/
- [x] T004 [P] Configure EditorConfig and Directory.Build.props for C# formatting standards in backend/

## Phase 3.2: Tests First (TDD) ⚠️ MUST COMPLETE BEFORE 3.3
**CRITICAL: These tests MUST be written and MUST FAIL before ANY implementation**

### MCP Tool Contract Tests
- [ ] T005 [P] Contract test add_variable tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/AddVariableToolTests.cs
- [ ] T006 [P] Contract test add_constraint tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/AddConstraintToolTests.cs  
- [ ] T007 [P] Contract test add_objective tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/AddObjectiveToolTests.cs
- [ ] T008 [P] Contract test solve tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/SolveToolTests.cs
- [ ] T009 [P] Contract test reset_problem tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/ResetProblemToolTests.cs
- [ ] T010 [P] Contract test get_problem_status tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/GetProblemStatusToolTests.cs

### Integration Scenario Tests
- [ ] T011 [P] Integration test for linear equality problem (quickstart example 1) in backend/tests/ConstraintSolver.IntegrationTests/Scenarios/LinearEqualityTests.cs
- [ ] T012 [P] Integration test for all-different constraint (quickstart example 2) in backend/tests/ConstraintSolver.IntegrationTests/Scenarios/AllDifferentTests.cs
- [ ] T013 [P] Integration test for optimization problem (quickstart example 3) in backend/tests/ConstraintSolver.IntegrationTests/Scenarios/OptimizationTests.cs
- [ ] T014 [P] Integration test for unsatisfiable problem (quickstart example 4) in backend/tests/ConstraintSolver.IntegrationTests/Scenarios/UnsatisfiableTests.cs

### MCP Protocol Tests
- [ ] T015 [P] MCP protocol compliance test for server initialization in backend/tests/ConstraintSolver.IntegrationTests/Protocol/McpProtocolTests.cs
- [ ] T016 [P] Session isolation test for concurrent clients in backend/tests/ConstraintSolver.IntegrationTests/Protocol/SessionIsolationTests.cs

## Phase 3.3: Core Implementation (ONLY after tests are failing)

### Domain Models
- [ ] T017 [P] Variable entity in backend/src/ConstraintSolver.McpServer/Models/Variable.cs
- [ ] T018 [P] Constraint entity and ConstraintType enum in backend/src/ConstraintSolver.McpServer/Models/Constraint.cs
- [ ] T019 [P] Problem entity and ProblemState enum in backend/src/ConstraintSolver.McpServer/Models/Problem.cs
- [ ] T020 [P] Objective entity and ObjectiveType enum in backend/src/ConstraintSolver.McpServer/Models/Objective.cs
- [ ] T021 [P] Solution entity and SolutionStatus enum in backend/src/ConstraintSolver.McpServer/Models/Solution.cs

### Core Services
- [ ] T022 [P] IConstraintSolver interface definition in backend/src/ConstraintSolver.McpServer/Services/IConstraintSolver.cs
- [ ] T023 CP-SAT solver implementation OrToolsSolver in backend/src/ConstraintSolver.McpServer/Services/OrToolsSolver.cs
- [ ] T024 [P] SessionManager for multi-client state management in backend/src/ConstraintSolver.McpServer/Services/SessionManager.cs

### MCP Tool Implementations
- [ ] T025 [P] AddVariableTool implementation in backend/src/ConstraintSolver.McpServer/Tools/AddVariableTool.cs
- [ ] T026 [P] AddConstraintTool implementation in backend/src/ConstraintSolver.McpServer/Tools/AddConstraintTool.cs
- [ ] T027 [P] AddObjectiveTool implementation in backend/src/ConstraintSolver.McpServer/Tools/AddObjectiveTool.cs
- [ ] T028 SolveTool implementation with timeout handling in backend/src/ConstraintSolver.McpServer/Tools/SolveTool.cs
- [ ] T029 [P] ResetProblemTool implementation in backend/src/ConstraintSolver.McpServer/Tools/ResetProblemTool.cs
- [ ] T030 [P] GetProblemStatusTool implementation in backend/src/ConstraintSolver.McpServer/Tools/GetProblemStatusTool.cs

## Phase 3.4: Integration & Server Assembly
- [ ] T031 McpConstraintServer class with tool registration in backend/src/ConstraintSolver.McpServer/McpConstraintServer.cs
- [ ] T032 Program.cs entry point with MCP server setup in backend/src/ConstraintSolver.McpServer/Program.cs
- [ ] T033 Dependency injection configuration for services in McpConstraintServer.cs
- [ ] T034 Error handling and logging middleware configuration in McpConstraintServer.cs

## Phase 3.5: Polish & Validation

### Unit Tests
- [ ] T035 [P] Unit tests for Variable model validation in backend/tests/ConstraintSolver.Tests/Models/VariableTests.cs
- [ ] T036 [P] Unit tests for Constraint model validation in backend/tests/ConstraintSolver.Tests/Models/ConstraintTests.cs
- [ ] T037 [P] Unit tests for Problem state management in backend/tests/ConstraintSolver.Tests/Models/ProblemTests.cs
- [ ] T038 [P] Unit tests for OrToolsSolver constraint mapping in backend/tests/ConstraintSolver.Tests/Services/OrToolsSolverTests.cs
- [ ] T039 [P] Unit tests for SessionManager concurrency in backend/tests/ConstraintSolver.Tests/Services/SessionManagerTests.cs

### Performance & Documentation
- [ ] T040 [P] Performance validation for 100+ variable problems (1-minute timeout compliance)
- [ ] T041 [P] Update README.md with installation and usage instructions
- [ ] T042 [P] Add inline XML documentation to all public APIs
- [ ] T043 Manual testing using quickstart examples to validate end-to-end functionality

## Dependencies
- Setup (T001-T004) before all other phases
- All tests (T005-T016) before implementation (T017-T034)
- Models (T017-T021) before services (T022-T024)
- Services (T022-T024) before tools (T025-T030)
- Tools (T025-T030) before server assembly (T031-T034)
- Core implementation (T017-T034) before polish (T035-T043)
- T023 (OrToolsSolver) blocks T028 (SolveTool) - CP-SAT integration dependency
- T024 (SessionManager) blocks T031 (McpConstraintServer) - session management dependency

## Parallel Execution Examples

### Phase 3.2 - Contract Tests (can run simultaneously)
```bash
# Launch T005-T010 together:
Task: "Contract test add_variable tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/AddVariableToolTests.cs"
Task: "Contract test add_constraint tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/AddConstraintToolTests.cs"
Task: "Contract test add_objective tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/AddObjectiveToolTests.cs"
Task: "Contract test solve tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/SolveToolTests.cs"
Task: "Contract test reset_problem tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/ResetProblemToolTests.cs"
Task: "Contract test get_problem_status tool in backend/tests/ConstraintSolver.IntegrationTests/Tools/GetProblemStatusToolTests.cs"
```

### Phase 3.3 - Models (independent entities)
```bash
# Launch T017-T021 together:
Task: "Variable entity in backend/src/ConstraintSolver.McpServer/Models/Variable.cs"
Task: "Constraint entity and ConstraintType enum in backend/src/ConstraintSolver.McpServer/Models/Constraint.cs"
Task: "Problem entity and ProblemState enum in backend/src/ConstraintSolver.McpServer/Models/Problem.cs"
Task: "Objective entity and ObjectiveType enum in backend/src/ConstraintSolver.McpServer/Models/Objective.cs"
Task: "Solution entity and SolutionStatus enum in backend/src/ConstraintSolver.McpServer/Models/Solution.cs"
```

### Phase 3.3 - MCP Tools (independent implementations)
```bash
# Launch T025-T027, T029-T030 together (T028 depends on T023):
Task: "AddVariableTool implementation in backend/src/ConstraintSolver.McpServer/Tools/AddVariableTool.cs"
Task: "AddConstraintTool implementation in backend/src/ConstraintSolver.McpServer/Tools/AddConstraintTool.cs"
Task: "AddObjectiveTool implementation in backend/src/ConstraintSolver.McpServer/Tools/AddObjectiveTool.cs"
Task: "ResetProblemTool implementation in backend/src/ConstraintSolver.McpServer/Tools/ResetProblemTool.cs"
Task: "GetProblemStatusTool implementation in backend/src/ConstraintSolver.McpServer/Tools/GetProblemStatusTool.cs"
```

## Notes
- **CP-SAT Integration**: Tasks involving Google OR-Tools CP-SAT solver require understanding of CpModel, CpSolver, IntVar APIs
- **MCP Protocol**: All tool implementations must follow MCP C# SDK patterns for tool registration and JSON-RPC handling
- **Session Management**: Multi-client support requires thread-safe session isolation
- **Testing Strategy**: Contract tests validate MCP protocol compliance; integration tests validate CP-SAT solver behavior
- **Performance**: 1-minute timeout compliance is critical for solve operations
- Verify all tests fail before implementing (TDD compliance)
- Commit after each task completion
- [P] tasks target different files with no shared dependencies

## Validation Checklist
*GATE: Checked before implementation begins*

- [x] All 6 MCP tools have corresponding contract tests (T005-T010)
- [x] All 5 entities have model creation tasks (T017-T021) 
- [x] All 4 quickstart scenarios have integration tests (T011-T014)
- [x] All tests come before implementation (Phase 3.2 before 3.3)
- [x] Parallel tasks are truly independent (different files, no dependencies)
- [x] Each task specifies exact file path in backend/ directory structure
- [x] No task modifies same file as another [P] task
- [x] CP-SAT solver dependencies properly sequenced (T023 before T028)