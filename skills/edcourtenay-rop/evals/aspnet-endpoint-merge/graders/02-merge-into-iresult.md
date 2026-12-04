---
type: llm
focus: trace
weight: 1
---

The pipeline ends with `Merge(Results.Ok, Results.BadRequest)` or an equivalent that collapses both tracks into an `IResult`, rather than manually switching on the result.
