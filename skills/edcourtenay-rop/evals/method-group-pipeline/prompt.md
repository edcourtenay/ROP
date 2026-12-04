---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I'm trying to build my validation pipeline from a static method with EdCourtenay.ROP:

```csharp
var pipeline = OrderService.Validate.BindAsync(CheckStockAsync);
```

The compiler says:

```
error CS0119: 'OrderService.Validate(Order)' is a method, which is not valid in the given context
```

Why doesn't this work, and what's the right way to compose it?
