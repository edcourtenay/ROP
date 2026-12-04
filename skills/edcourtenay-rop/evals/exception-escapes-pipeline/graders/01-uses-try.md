---
type: llm
focus: trace
weight: 1
---

The fix converts the throwing bank call into a failure with `Result.Try`, `TryBind`, `TryAsync`, or `TryBindAsync` (or the equivalent function-wrapped `Try`/`TryBind` extension), rather than catching exceptions by hand.
