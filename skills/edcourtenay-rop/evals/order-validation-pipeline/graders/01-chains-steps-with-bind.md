---
type: llm
focus: trace
weight: 1
---

The validation composes the steps with `Bind` so that a failure skips the remaining steps, rather than nesting conditionals or running every check.
