---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I'm building a minimal API in ASP.NET Core (net11.0) with an endpoint that calls a service returning `Result<TransferResponse, TransferError>` from the EdCourtenay.ROP package. On success I want 200 with the DTO; on failure 400 with ProblemDetails.

What's the cleanest way to end the pipeline? Show the endpoint code.
