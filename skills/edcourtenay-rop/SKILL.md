---
name: edcourtenay-rop
description: Use this skill whenever C# code should express operations that can succeed or fail with the EdCourtenay.ROP library — chaining validation or business steps, replacing exception-driven control flow with success/failure tracks, converting if/else + try/catch code into railway style, or writing/reviewing a `Result<TSuccess, TFailure>` pipeline. Trigger on mentions of EdCourtenay.ROP, ROP, railway-oriented programming, result pipelines, or the operations Bind, Map, MapFailure, BindFailure, Tee, Handle, Merge, Try and ToAsync in C# — even when the user doesn't name the library. Also use when adding or upgrading the NuGet package, when code using the library misbehaves (exceptions escaping a pipeline, default-initialised results, ambiguous track types), when the ROP0001–ROP0003 diagnostics appear, or when Handle calls from the 1.x API no longer compile. Not for non-C# result-type discussions or other C# result libraries unless the user is moving to EdCourtenay.ROP.
---

# EdCourtenay.ROP

EdCourtenay.ROP is a C# library for composing operations that can succeed or fail. A `Result<TSuccess, TFailure>` carries a value on one of two tracks. Operations composed with `Bind` run only when the result is a success; a failure bypasses subsequent steps unchanged until something handles it. Use it to make expected failures part of the type system instead of exceptions or nested `if` checks.

## Fast facts (get these right first)

- **Package**: `EdCourtenay.ROP` on NuGet; namespace `EdCourtenay.ROP`. Latest line is **2.x** (2.0.0). Source: `github.com/edcourtenay/ROP`.
- **Target framework**: the package targets **net11.0** only. A consuming project must target net11.0 or later, and its `LangVersion` must be 15 or above (the default for net11.0) — `Result<,>` is a C# 15 `union`, and pattern matching or assigning its cases needs union support (CS9260 if the language version is pinned lower). Do not add the package to a net8/9/10 project without flagging the mismatch.
- **The analyzer ships inside the package** and runs automatically: ROP0001 is an **error**, ROP0002 and ROP0003 are **warnings**. Projects with `TreatWarningsAsErrors` will fail builds on ROP0002/ROP0003.
- **`Handle` in 2.x requires both actions.** A call with only a success action is 1.x code; the fix is `Tee`/`TeeFailure` (see Migrating from 1.x).

## When to use it — and when not to

Reach for ROP when failures are **expected outcomes**: validation, business rules, "not found", payment declined, upstream service unavailable. The pipeline makes the happy path linear and the failure path explicit.

Keep plain exceptions for **bugs and unrecoverable errors** (broken invariants, null dereferences, cancelled work). The railway operations deliberately do **not** catch exceptions thrown by your steps — only `Try`/`TryBind` convert exceptions into failures, and `OperationCanceledException` is never converted.

## Getting started

```shell
dotnet add package EdCourtenay.ROP
```

```csharp
using EdCourtenay.ROP;
```

## The Result type

`Result<TSuccess, TFailure>` is a union of two cases. Create it by assigning either case type — both convert implicitly:

```csharp
Result<int, string> ok = 5;                    // success track
Result<int, string> bad = "number too small";  // failure track
```

Read it by pattern matching. The compiler knows the two cases, so a switch that misses one warns (CS8509):

```csharp
var message = result switch
{
    int value => $"Got {value}",
    string error => $"Failed: {error}"
};
```

Rules that matter:

- **The two track types must differ** (ROP0001). Using the same type for both is an error: a value could not be told apart from an error.
- **Avoid track types that convert to each other** (ROP0003), such as `Result<object, string>` or `Result<long, int>`. The most specific conversion wins, so `Result<long, int> r = 5;` puts `5` on the *failure* track. Prefer unrelated types.
- **Never default-initialise** a result (ROP0002). `default`, `default(Result<,>)` and `new Result<,>()` produce a value on neither track: `IsValid` is `false` and every operation throws `ArgumentOutOfRangeException`. The same applies to results created from a null reference or a null nullable value.

## Operations

| Operation | Acts on | Function shape it takes | Notes |
| --- | --- | --- | --- |
| `Bind` | success | `Func<TSuccessIn, Result<TSuccessOut, TFailure>>` | Chains result-producing steps; failure passes through |
| `BindFailure` | failure | `Func<TFailureIn, Result<TSuccess, TFailureOut>>` | Runs only on failure; can recover to success |
| `Map` | success | `Func<TSuccessIn, TSuccessOut>` | Plain transform, cannot fail |
| `MapFailure` | failure | `Func<TFailureIn, TFailureOut>` | Plain transform of the error; may change its type |
| `Tee` | success | `Action<TSuccess>` | Side effect (logging, metrics); returns the original result |
| `TeeFailure` | failure | `Action<TFailure>` | Side effect on the error track; returns the original result |
| `Handle` | either | `Action<TSuccess>`, `Action<TFailure>` | Terminal side effect; **both actions required**; returns `void` |
| `Merge` | either | `Func<TSuccess, TOutput>`, `Func<TFailure, TOutput>` | Terminal; collapses both tracks into one `TOutput` |
| `Lift` | — | — | Wraps a value (or a single-track function) as a success: `5.Lift<int, string>()` |
| `Switch` | — | `Func<TInput, TSuccess>` | Applies a single-track function and wraps its output as a success |
| `Try` | — | `Func<Exception, TFailure>` converter | Converts a thrown exception into a failure |
| `TryBind` | — | `Func<Exception, TFailure>` converter | Same, for a step that returns a `Result` but may throw |
| `ToAsync` | — | — | Wraps a result or result-producing function in a task |

Every operation also has an asynchronous form — `BindAsync`, `BindFailureAsync`, `MapAsync`, `MapFailureAsync`, `TeeAsync`, `TeeFailureAsync`, `HandleAsync`, `MergeAsync`, `LiftAsync`, `SwitchAsync`, `TryAsync`, `TryBindAsync` — and a form that composes result-producing functions before their input is supplied. `references/api.md` lists every overload.

## Three call shapes

Each operation comes in up to three shapes. Picking the wrong one is the most common source of compile errors.

**1. On a result — runs immediately.** `Bind`, `Map`, `Tee` and friends extend `Result<TSuccess, TFailure>`:

```csharp
Result<int, string> CheckMaximum(int value) =>
    value > 10 ? "Number too large" : value;

Result<int, string> result = 5;
var doubled = result.Map(x => x * 2);        // Result<int, string>
var next = result.Bind(CheckMaximum);        // Result<int, string>
```

**2. On a result-producing function — composes a pipeline.** The same operations extend `Func<TInput, Result<TSuccess, TFailure>>`, returning a new function that runs when you supply the input:

```csharp
Func<int, Result<int, string>> CheckMinimum =
    value => value < 5 ? "Number too small" : value;

Func<int, Result<int, string>> CheckMaximum =
    value => value > 10 ? "Number too large" : value;

var check = CheckMinimum
    .Bind(CheckMaximum)
    .Map(value => value * 2);

var result = check(7);   // the pipeline runs here
```

**3. Async — continuations and results become tasks.** `*Async` methods take async continuations (`Func<T, Task<...>>`) and return `Task<Result<...>>` (or `Func<TInput, Task<Result<...>>>` when composing functions). Await the final call:

```csharp
var result = await Validate(order)
    .BindAsync(ReserveStockAsync)
    .BindAsync(ChargeAsync);
```

### The lambda inference trap

When the compiler must infer the result type **from the lambda body**, a bare value does not infer through the union's implicit conversion (CS0411). This bites `Bind`/`BindFailure` calls that return a raw value:

```csharp
// Does not compile: cannot infer TSuccessOut from 'x * 2'
var bad = result.Bind(x => x * 2);

// Compiles: cast tells the compiler the result type
var good = result.Bind(x => (Result<int, string>)(x * 2));

// Best: a plain transform is Map, not Bind — no cast needed
var best = result.Map(x => x * 2);
```

A method group works as an *argument* (`result.Bind(CheckMaximum)`), and a variable typed `Func<T, Result<...>>` works everywhere; only inline lambdas that produce a raw value need the cast. Prefer passing method groups directly wherever they match — `.Bind(Validate)`, `.Merge(Results.Ok, ToProblemDetails)` — rather than wrapping them in lambdas; it reads better and sidesteps inference entirely. A ternary whose branches are the case types (`condition ? value : new SomeError(...)`) also works without a cast because the target type is known from context.

One more receiver rule: extension calls cannot be invoked directly on a method group. `OrderService.Validate.BindAsync(...)` fails with CS0119 — assign the method to a `Func<...>` variable first:

```csharp
Func<Order, Result<Order, OrderError>> validate = OrderService.Validate;
var pipeline = validate.BindAsync(CheckStockAsync);
```

## Patterns

### Validation chain

Steps that share one success type and one error type compose directly:

```csharp
private Result<Order, OrderError> ValidateCustomer(Order order) =>
    customers.Exists(order.CustomerId) ? order : new OrderError.CustomerNotFound(order.CustomerId);

private Result<Order, OrderError> ValidateItems(Order order) =>
    order.Items.Count > 0 ? order : new OrderError.EmptyBasket();

public Result<Order, OrderError> Validate(Order order) =>
    ValidateCustomer(order)
        .Bind(ValidateItems);
```

A service can also hold each step as a `Func<...>` and compose them once, instead of composing methods on every call:

```csharp
public class OrderValidationService
{
    private Func<Order, Result<Order, OrderError>> ValidateCustomer =>
        order => customers.Exists(order.CustomerId) ? order : new OrderError.CustomerNotFound(order.CustomerId);

    private Func<Order, Result<Order, OrderError>> ValidateItems =>
        order => order.Items.Count > 0 ? order : new OrderError.EmptyBasket();

    public Func<Order, Result<Order, OrderError>> Validate =>
        ValidateCustomer.Bind(ValidateItems);
}
```

This suits steps that are naturally standalone and a composed delegate that is reused or passed on; call sites read the same either way (`service.Validate(order)`). It is not always the right choice: a property recomposes the pipeline on each access, so cache it in a field if it is hot, and prefer a method when the service is interface-driven — a method leaves implementations free, while a `Func<...>` property commits them to returning a delegate.

### Model errors as a closed hierarchy

The failure track can be a C# 15 closed record hierarchy, so consumers switch exhaustively:

```csharp
public closed record TransferError
{
    public sealed record InsufficientFunds : TransferError;
    public sealed record AccountNotRecognised(string Field, string Account) : TransferError;
}
```

### Side effects that don't disturb the pipeline

`Tee` and `TeeFailure` observe a track and return the original result, so they slot into the middle of a chain:

```csharp
var result = Validate(request)
    .Tee(_ => logger.LogInformation("Validated"))
    .Bind(Transfer)
    .TeeFailure(error => logger.LogWarning("Transfer failed: {Error}", error));
```

### Terminal handling

`Handle` is for a final side effect on either track — both actions are required:

```csharp
result.Handle(
    value => Console.WriteLine($"OK: {value}"),
    error => Console.WriteLine($"Failed: {error}"));
```

`Merge` is for turning both tracks into one value, for example an HTTP result:

```csharp
string message = result.Merge(
    value => value.ToString(),
    error => error);
```

### Converting exceptions with Try / TryBind

Wrap a call that may throw an expected exception so it joins the failure track:

```csharp
// A function that returns a value and may throw
return Result.Try(
        () => gateway.Charge(account, amount),
        exception => new PaymentError.Declined(exception.Message))
    .Map(receipt => receipt.Reference);

// An existing step that returns Result<T, E> but may throw before returning
Func<Order, Result<Receipt, OrderError>> charge = order => gateway.Charge(order);
var safeCharge = charge.TryBind(exception => new OrderError.PaymentFailed(exception.Message));
```

`Try`/`TryAsync` are static methods on `Result`; `Try`/`TryAsync`/`TryBind`/`TryBindAsync` also exist as extensions on functions. None of them convert `OperationCanceledException` — cancellation always propagates.

Type the converter's return as the pipeline's failure type when it constructs a derived case. An inline lambda infers the *derived* type, so `Result.Try(..., ex => new PaymentError.Declined(ex.Message))` produces `Result<..., PaymentError.Declined>`, which will not convert to `Result<..., PaymentError>` (CS0029). Fix it with a named converter, a cast, or explicit type arguments:

```csharp
static PaymentError ToPaymentError(Exception ex) => new PaymentError.Declined(ex.Message);
var result = Result.Try(() => gateway.Charge(account, amount), ToPaymentError);

// or: ex => (PaymentError)new PaymentError.Declined(ex.Message)
// or: Result.Try<Receipt, PaymentError>(() => gateway.Charge(account, amount), ex => new PaymentError.Declined(ex.Message))
```

The same applies to `TryAsync`, `TryBind` and `TryBindAsync` converters.

### Async pipeline

```csharp
public async Task<Result<Receipt, OrderError>> ProcessAsync(Order order) =>
    await Validate(order)
        .BindAsync(ReserveStockAsync)   // Func<Order, Task<Result<Order, OrderError>>>
        .BindAsync(ChargeAsync)         // Func<Order, Task<Result<Receipt, OrderError>>>
        .TeeAsync(receipt => audit.WriteAsync(receipt));
```

To compose the whole pipeline from the input — sync and async steps alike — lift the value first and pass method groups directly:

```csharp
public Func<Order, Task<Result<Receipt, OrderError>>> BuildPipeline =
    order => order.Lift<Order, OrderError>()
        .Bind(Validate)
        .BindAsync(ReserveStockAsync)
        .BindAsync(ChargeAsync);
```

### ASP.NET Core endpoint

`Map`/`MapFailure` shape the two outcomes, then `Merge` collapses them into `IResult`:

```csharp
app.MapPost("/api/transfer", (ValidationService validation, TransferService transfer, TransferRequest request) =>
    validation.ValidateRequest(request)
        .Tee(_ => app.Logger.LogInformation("Accounts validated"))
        .Bind(transfer.CheckSufficientFunds)
        .Bind(transfer.RingfenceSourceAmount)
        .Bind(transfer.TransferRingfencedAmount)
        .TeeFailure(error => app.Logger.LogWarning("Transfer failed: {Error}", error))
        .Map(r => new TransferResponse(r.FromAccount, r.ToAccount, r.TransferAmount))
        .MapFailure(error => new ProblemDetails { Title = "Transfer failed", Detail = error.ToString(), Status = 400 })
        .Merge(Results.Ok, Results.BadRequest));
```

## Pitfalls

- **Exceptions are not caught by the railway operations.** If a step can throw an expected exception, wrap it with `Try`/`TryBind`; otherwise the exception escapes the pipeline. `OperationCanceledException` always propagates.
- **`Bind` vs `Map`:** `Bind` takes a function that returns a `Result`; `Map` takes a plain function. Passing a plain function to `Bind` gives CS0411 unless you cast — usually the right fix is `Map`.
- **`MapFailure` vs `BindFailure`:** `MapFailure` only rewrites the error; `BindFailure` may return a success and recover.
- **Watch converter lambdas and method-group receivers.** An inline converter that constructs a derived error case infers the derived type (CS0029) — type the converter to the base failure type. And extension calls need a delegate receiver: `OrderService.Validate.BindAsync(...)` fails (CS0119) until the method is assigned to a `Func<...>` variable.
- **Single-action `Handle` does not compile in 2.x.** Use `Tee` for the success side or `TeeFailure` for the failure side.
- **Don't create results from `null`.** A null reference (or null nullable value) matches neither case, and the result becomes invalid.
- **Value-type tracks are boxed** inside the union; that is normally fine, but avoid this library on hot paths where every allocation counts.
- **A `switch` over a result that misses a case warns (CS8509).** Match both cases; there is no default arm to add.

## Analyzer rules

| Rule | Severity | Reported for |
| --- | --- | --- |
| ROP0001 | error | `Result<T, T>` — same type on both tracks |
| ROP0002 | warning | `default`, `default(Result<,>)`, `new Result<,>()` |
| ROP0003 | warning | Track types where one converts implicitly to the other |

Severity is configurable per project in `.editorconfig`, for example:

```ini
dotnet_diagnostic.ROP0002.severity = error
```

## Migrating from 1.x

- `Handle` and `HandleAsync` now require **both** track actions. Replace calls that passed only a success action with `Tee`/`TeeAsync`; calls that passed only a failure action with `TeeFailure`/`TeeFailureAsync`; or pass an explicit second action.
- 2.0 added the `Try`/`TryBind` helpers and the ROP0002/ROP0003 analyzer rules. The new warnings can surface as errors in projects with `TreatWarningsAsErrors`.
- `Result` gained `IsValid` and a track-labelled `ToString` in 2.0.

## Full API reference

Read `references/api.md` for every public overload with its exact signature — useful when overload resolution is unclear or when composing function and async forms.
