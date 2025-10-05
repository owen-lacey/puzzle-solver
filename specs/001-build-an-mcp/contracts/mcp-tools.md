# MCP Tool Contracts

## Tool: add_variable

**Description**: Define an integer variable with a domain (range of possible values)

**Input Schema**:
```json
{
  "type": "object",
  "properties": {
    "name": {
      "type": "string",
      "description": "Unique name for the variable",
      "pattern": "^[a-zA-Z_][a-zA-Z0-9_]*$",
      "minLength": 1,
      "maxLength": 50
    },
    "min_value": {
      "type": "integer",
      "description": "Minimum value in the variable's domain",
      "minimum": -1000000,
      "maximum": 1000000
    },
    "max_value": {
      "type": "integer",
      "description": "Maximum value in the variable's domain",
      "minimum": -1000000,
      "maximum": 1000000
    }
  },
  "required": ["name", "min_value", "max_value"],
  "additionalProperties": false
}
```

**Output Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {
      "type": "boolean",
      "description": "Whether the variable was successfully added"
    },
    "message": {
      "type": "string",
      "description": "Success confirmation or error details"
    },
    "variable": {
      "type": "object",
      "properties": {
        "name": {"type": "string"},
        "min_value": {"type": "integer"},
        "max_value": {"type": "integer"},
        "domain_size": {"type": "integer"}
      }
    }
  },
  "required": ["success", "message"]
}
```

**Error Conditions**:
- Variable name already exists in session
- min_value > max_value
- Invalid variable name format

---

## Tool: add_constraint

**Description**: Add a constraint between variables that must be satisfied

**Input Schema**:
```json
{
  "type": "object",
  "properties": {
    "type": {
      "type": "string",
      "enum": [
        "linear_equal", "linear_not_equal", "linear_less_equal", 
        "linear_greater_equal", "all_different", "bool_or", "bool_and",
        "implication", "element"
      ],
      "description": "Type of CP-SAT constraint to add"
    },
    "variables": {
      "type": "array",
      "items": {"type": "string"},
      "description": "Names of variables involved in the constraint",
      "minItems": 1,
      "maxItems": 100
    },
    "value": {
      "type": "integer",
      "description": "Constant value for constraints involving constants",
      "minimum": -1000000,
      "maximum": 1000000
    },
    "coefficients": {
      "type": "array",
      "items": {"type": "integer"},
      "description": "Coefficients for sum constraints (optional, defaults to 1 for each variable)"
    }
  },
  "required": ["type", "variables"],
  "additionalProperties": false
}
```

**Output Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {"type": "boolean"},
    "message": {"type": "string"},
    "constraint_id": {"type": "string"},
    "description": {"type": "string"}
  },
  "required": ["success", "message"]
}
```

**Error Conditions**:
- Referenced variable does not exist
- Invalid constraint type for number of variables
- Missing required value parameter for linear constraints
- Coefficients array length doesn't match variables array
- Invalid linear expression (CP-SAT constraint validation failure)

---

## Tool: add_objective

**Description**: Set an optimization objective to minimize or maximize

**Input Schema**:
```json
{
  "type": "object",
  "properties": {
    "type": {
      "type": "string",
      "enum": ["minimize", "maximize"],
      "description": "Whether to minimize or maximize the objective"
    },
    "variables": {
      "type": "array",
      "items": {"type": "string"},
      "description": "Names of variables in the objective expression",
      "minItems": 1,
      "maxItems": 100
    },
    "coefficients": {
      "type": "array",
      "items": {"type": "number"},
      "description": "Coefficients for each variable in the expression",
      "minItems": 1,
      "maxItems": 100
    }
  },
  "required": ["type", "variables", "coefficients"],
  "additionalProperties": false
}
```

**Output Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {"type": "boolean"},
    "message": {"type": "string"},
    "objective": {
      "type": "object",
      "properties": {
        "type": {"type": "string"},
        "expression": {"type": "string"},
        "variables": {"type": "array", "items": {"type": "string"}}
      }
    }
  },
  "required": ["success", "message"]
}
```

**Error Conditions**:
- Referenced variable does not exist
- Variables and coefficients arrays have different lengths
- No variables defined in session

---

## Tool: solve

**Description**: Solve the constraint satisfaction problem and return a solution

**Input Schema**:
```json
{
  "type": "object",
  "properties": {
    "timeout_seconds": {
      "type": "integer",
      "description": "Maximum time to spend solving (1-60 seconds)",
      "minimum": 1,
      "maximum": 60,
      "default": 60
    },
    "find_all_solutions": {
      "type": "boolean",
      "description": "Whether to find all solutions or just one",
      "default": false
    }
  },
  "additionalProperties": false
}
```

**Output Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {"type": "boolean"},
    "status": {
      "type": "string",
      "enum": ["optimal", "feasible", "infeasible", "model_invalid", "unknown"]
    },
    "message": {"type": "string"},
    "solution": {
      "type": "object",
      "patternProperties": {
        "^[a-zA-Z_][a-zA-Z0-9_]*$": {"type": "integer"}
      },
      "description": "Variable assignments from CP-SAT solver (variable_name -> value)"
    },
    "objective_value": {
      "type": "integer",
      "description": "Value of objective function from CP-SAT (if objective defined)"
    },
    "solve_time_ms": {"type": "integer"},
    "additional_solutions": {
      "type": "array",
      "items": {
        "type": "object",
        "patternProperties": {
          "^[a-zA-Z_][a-zA-Z0-9_]*$": {"type": "integer"}
        }
      },
      "description": "Additional solutions if find_all_solutions=true"
    }
  },
  "required": ["success", "status", "message"]
}
```

**Error Conditions**:
- No variables defined in session
- No constraints defined (optional warning)
- CP-SAT solver timeout exceeded (status=unknown)
- CP-SAT model validation failure (status=model_invalid)
- Internal CP-SAT solver error

---

## Tool: reset_problem

**Description**: Clear all variables, constraints, and objectives from the current session

**Input Schema**:
```json
{
  "type": "object",
  "additionalProperties": false
}
```

**Output Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {"type": "boolean"},
    "message": {"type": "string"},
    "cleared": {
      "type": "object",
      "properties": {
        "variables_count": {"type": "integer"},
        "constraints_count": {"type": "integer"},
        "had_objective": {"type": "boolean"}
      }
    }
  },
  "required": ["success", "message"]
}
```

---

## Tool: get_problem_status

**Description**: Get current status of the constraint problem in the session

**Input Schema**:
```json
{
  "type": "object",
  "additionalProperties": false
}
```

**Output Schema**:
```json
{
  "type": "object",
  "properties": {
    "success": {"type": "boolean"},
    "problem_state": {
      "type": "string",
      "enum": ["empty", "defined", "solved", "unsatisfiable", "timeout"]
    },
    "variables": {
      "type": "array",
      "items": {
        "type": "object",
        "properties": {
          "name": {"type": "string"},
          "min_value": {"type": "integer"},
          "max_value": {"type": "integer"},
          "current_value": {"type": ["integer", "null"]}
        }
      }
    },
    "constraints_count": {"type": "integer"},
    "has_objective": {"type": "boolean"},
    "last_solve_time": {"type": ["string", "null"]}
  },
  "required": ["success", "problem_state"]
}
```