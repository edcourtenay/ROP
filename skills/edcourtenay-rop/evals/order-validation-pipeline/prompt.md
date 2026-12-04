---
tags: [edcourtenay-rop]
max_turns: 20
timeout_seconds: 600
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

I'm writing an order-processing service in C# (net11.0) and the validation is turning into nested ifs that each return a different error object. I'd like to do this railway-oriented-programming style with the EdCourtenay.ROP NuGet package.

The flow is:
1. Check the customer exists — fail with a CustomerNotFound error carrying the customer id
2. Check the basket isn't empty — fail with an EmptyBasket error
3. Check stock for every item — fail with an OutOfStock error carrying the SKU

Each step needs the previous step's output, and the first failure should skip the rest. Write the validation code and show how a caller gets either the validated order or the error. Save the code as OrderValidation.cs.
