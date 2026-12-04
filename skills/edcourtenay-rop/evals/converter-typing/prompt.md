---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Help — I added exception handling to my payment step with EdCourtenay.ROP and now the compiler complains:

```
error CS0029: Cannot implicitly convert type 'Result<Receipt, PaymentError.Declined>' to 'Result<Receipt, PaymentError>'
```

The line is:

```csharp
var result = Result.Try(() => gateway.Charge(account, amount), ex => new PaymentError.Declined(ex.Message));
```

`PaymentError` is an abstract record with a `Declined` case. I don't want to flatten my error hierarchy. How do I fix this?
