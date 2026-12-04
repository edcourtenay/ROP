---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I have a synchronous pipeline using EdCourtenay.ROP and now two steps need to become async: `CheckStockAsync` returns `Task<Result<Order, OrderError>>` and `ChargeAsync` returns `Task<Result<Receipt, OrderError>>`. The first step, `Validate(order)`, stays synchronous and returns `Result<Order, OrderError>`.

Show me the async version of the pipeline and how to call it from an async method. I'm on net11.0.
