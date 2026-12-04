---
type: llm
focus: trace
weight: 1
---

Fixes the error while keeping the error hierarchy — a named converter typed to return `PaymentError`, a cast to `PaymentError` in the lambda, or explicit type arguments — rather than flattening the error types.
