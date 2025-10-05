# Data Model: MCP Integer Constraint Solver

## Core Entities

### Variable
**Purpose**: Represents an integer decision variable in the constraint problem

**Fields**:
- `Name` (string): Unique identifier for the variable within a session
- `MinValue` (int): Lower bound of the variable's domain (inclusive)
- `MaxValue` (int): Upper bound of the variable's domain (inclusive)
- `Value` (int?): Assigned value after solving (null before solving)

**Validation Rules**:
- Name must be non-empty and unique within session
- MinValue ≤ MaxValue
- If Value is set, MinValue ≤ Value ≤ MaxValue

**State Transitions**:
- Created → Defined (when added to problem)
- Defined → Assigned (when solution found)
- Assigned → Defined (when problem reset)

### Constraint
**Purpose**: Represents a mathematical relationship between variables that must be satisfied

**Fields**:
- `Id` (Guid): Unique identifier for the constraint
- `Type` (ConstraintType): The type of constraint (equality, inequality, etc.)
- `Variables` (List<string>): Names of variables involved in the constraint
- `Parameters` (Dictionary<string, object>): Type-specific parameters (constants, operators)
- `Description` (string): Human-readable description of the constraint

**Constraint Types** (aligned with CP-SAT solver capabilities):
- `LinearEqual`: Linear expression equals constant (maps to `model.Add(expr == value)`)
- `LinearNotEqual`: Linear expression not equals constant (maps to `model.Add(expr != value)`)
- `LinearLessEqual`: Linear expression ≤ constant (maps to `model.Add(expr <= value)`)
- `LinearGreaterEqual`: Linear expression ≥ constant (maps to `model.Add(expr >= value)`)
- `AllDifferent`: All variables have different values (maps to `model.AddAllDifferent()`)
- `BoolOr`: At least one boolean constraint true (maps to `model.AddBoolOr()`)
- `BoolAnd`: All boolean constraints true (maps to `model.AddBoolAnd()`)
- `Implication`: If-then constraint (maps to `model.AddImplication()`)
- `Element`: Array indexing constraint (maps to `model.AddElement()`)

**Note**: CP-SAT uses linear expressions for most constraints. Simple variable constraints (var = 5) are represented as linear expressions with coefficient 1.

**Validation Rules**:
- All variable names in Variables list must reference existing variables
- Parameters must contain required keys for the constraint type
- Type-specific parameter validation (e.g., constants must be integers)

### Problem
**Purpose**: Container for all variables, constraints, and objectives in a session

**Fields**:
- `SessionId` (Guid): Unique identifier for the client session
- `Variables` (Dictionary<string, Variable>): All defined variables by name
- `Constraints` (List<Constraint>): All defined constraints
- `Objective` (Objective?): Optional optimization objective
- `State` (ProblemState): Current state of the problem
- `LastSolved` (DateTime?): Timestamp of last solve operation

**State Values**:
- `Empty`: No variables or constraints defined
- `Defined`: Variables and constraints defined, ready to solve
- `Solved`: Solution found and assigned to variables
- `Unsatisfiable`: No solution exists for the current constraints
- `Timeout`: Solver exceeded time limit

**Validation Rules**:
- Cannot solve if State is Empty
- Cannot add constraints referencing undefined variables
- Variables cannot be removed if referenced by constraints

### Objective
**Purpose**: Defines optimization goal for the constraint problem (optional)

**Fields**:
- `Type` (ObjectiveType): Minimize or maximize
- `Expression` (LinearExpression): Linear combination of variables to optimize
- `Description` (string): Human-readable description

**Objective Types**:
- `Minimize`: Find solution that minimizes the expression value
- `Maximize`: Find solution that maximizes the expression value

**Expression Format**:
- Coefficients and variable names (e.g., "2*x + 3*y - z")
- Must reference only defined variables
- All coefficients must be numeric

### Solution
**Purpose**: Result of solving a constraint satisfaction problem via CP-SAT

**Fields**:
- `Status` (CpSolverStatus): CP-SAT solver status enum
- `Assignments` (Dictionary<string, long>): Variable name to value mappings (CP-SAT uses long)
- `ObjectiveValue` (long?): Value of objective function (if objective defined)
- `SolveTime` (TimeSpan): Time taken to solve
- `Message` (string): Additional information or error details

**CP-SAT Solution Status** (maps directly to CpSolverStatus):
- `Optimal`: Solution found and proven optimal
- `Feasible`: Solution found but optimality not proven
- `Infeasible`: No solution exists that satisfies all constraints
- `ModelInvalid`: Model has errors or inconsistencies
- `Unknown`: Solver stopped before finding solution (typically timeout)

## Entity Relationships

```
Problem (1) ──→ (0..*) Variable
Problem (1) ──→ (0..*) Constraint
Problem (1) ──→ (0..1) Objective
Constraint (1) ──→ (1..*) Variable [references by name]
Objective (1) ──→ (1..*) Variable [references by name]
Problem (1) ──→ (0..1) Solution [last solve result]
```

## Data Flow

1. **Problem Setup**:
   - Client creates variables with domains
   - Variables added to Problem.Variables dictionary
   - Problem.State transitions to Defined when first variable added

2. **Constraint Definition**:
   - Client defines constraints referencing variables
   - Constraint validation ensures all variable references exist
   - Constraints added to Problem.Constraints list

3. **Objective Setting** (Optional):
   - Client defines optimization objective
   - Expression validated against existing variables
   - Objective assigned to Problem.Objective

4. **Solving**:
   - Solver processes Problem.Variables, Problem.Constraints, Problem.Objective
   - Solution generated with status and variable assignments
   - Variable.Value fields updated with solution
   - Problem.State updated based on solution status

5. **Session Management**:
   - Each client session maintains independent Problem instance
   - Sessions identified by Problem.SessionId
   - Session state persists across MCP tool calls until reset

## Implementation Notes

- All entities implement proper equality and hash code methods for collections
- Validation logic centralized in entity constructors and setters
- Immutable entities where possible (Constraint, Objective) to prevent invalid state
- Problem entity is mutable to support incremental constraint building
- Thread-safe access patterns for concurrent client sessions