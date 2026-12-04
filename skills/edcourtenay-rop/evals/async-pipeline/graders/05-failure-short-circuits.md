---
type: llm
focus: trace
weight: 1
---

A failure from Validate or CheckStockAsync skips ChargeAsync and propagates unchanged to the caller (verifiable by rebuilding and running the failure paths).
