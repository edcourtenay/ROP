---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I upgraded EdCourtenay.ROP from 1.3 to 2.0 and this line no longer compiles:

```csharp
result.Handle(value => logger.LogInformation("Processed {Value}", value));
```

What changed, and what's the best replacement?
