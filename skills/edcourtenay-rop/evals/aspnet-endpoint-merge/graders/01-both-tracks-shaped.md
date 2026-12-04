---
type: llm
focus: trace
weight: 1
---

The endpoint returns the service's success payload as the 200 response body and converts a failure into ProblemDetails, shaping both tracks with the library's operations (Map/MapFailure or the Merge continuations) rather than manually switching on the result.
