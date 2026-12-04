---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I've got a transfer pipeline using EdCourtenay.ROP and it mostly works, but when the bank API is down the whole request fails with an unhandled HttpRequestException instead of coming back on the failure track. Here's the relevant code:

```csharp
public Result<TransferResult, TransferError> Transfer(TransferRequest request) =>
    CheckSufficientFunds(request)
        .Bind(RingfenceSourceAmount)
        .Bind(ExecuteTransfer);   // calls bankClient.TransferFunds(...) which throws HttpRequestException when the bank is down

private Result<TransferResult, TransferError> ExecuteTransfer(RingfencedTransfer request)
{
    var reference = bankClient.TransferFunds(request.AccountFrom, request.AccountTo, request.Amount);
    return new TransferResult(request, reference);
}
```

How do I make the bank call join the failure track instead of escaping? Show the fixed code.
