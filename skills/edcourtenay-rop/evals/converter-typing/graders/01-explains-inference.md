---
type: llm
focus: trace
weight: 1
---

Explains that the inline converter lambda infers the derived case type (`PaymentError.Declined`) as the failure type, which is why the result does not convert to `Result<..., PaymentError>`.
