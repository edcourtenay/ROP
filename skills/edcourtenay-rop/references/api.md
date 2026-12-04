# EdCourtenay.ROP — full API reference

Every public method in the `EdCourtenay.ROP` namespace, grouped by operation. All types are in `EdCourtenay.ROP`; add `using EdCourtenay.ROP;` to consume them.

Notation: `TSuccess`/`TFailure` are the result's track types, `TInput` is the input of a composed result-producing function, and `*Async` methods take `Task`-returning continuations. "Result-producing function" means `Func<TInput, Result<TSuccess, TFailure>>` (or a `Task`-returning variant).

## The Result type

```csharp
public union Result<TSuccess, TFailure>(TSuccess, TFailure)
{
    public bool IsValid { get; }   // false for default-initialised or null-created values
    public override string ToString(); // "Success: …", "Failure: …" or "(uninitialised)"
}
```

- Create from either case type via implicit conversion: `Result<int, string> r = 5;` or `= "error";`
- A default-initialised, null-reference, or null-nullable value matches neither case: `IsValid` is `false` and every operation throws `ArgumentOutOfRangeException`.
- `TSuccess` and `TFailure` must be different, unrelated types (analyzers ROP0001/ROP0003).

## Static helpers (`Result`)

```csharp
// Runs func; a thrown exception becomes a failure via onException.
Result<TSuccess, TFailure> Result.Try<TSuccess, TFailure>(
    Func<TSuccess> func,
    Func<Exception, TFailure> onException)

// Same for an async func; a thrown exception or task fault becomes a failure.
Task<Result<TSuccess, TFailure>> Result.TryAsync<TSuccess, TFailure>(
    Func<Task<TSuccess>> func,
    Func<Exception, TFailure> onException)
```

`OperationCanceledException` is never converted by any `Try*` method; it always propagates.

If the converter constructs a derived error case, annotate it to return the base failure type — an inline lambda infers the derived type, and the result will not convert to the pipeline's `Result<..., TFailure>` (CS0029). A named converter, a cast, or explicit type arguments all work.

## Bind / BindFailure

`Bind` chains a result-producing function on success; a failure passes through. `BindFailure` runs on failure and can recover to a success.

```csharp
// Bind — Result
Result<TSuccessOut, TFailure> Bind<TSuccessIn, TSuccessOut, TFailure>(
    this Result<TSuccessIn, TFailure> twoTrackInput,
    Func<TSuccessIn, Result<TSuccessOut, TFailure>> switchFunction)

// Bind — result-producing function
Func<TInput, Result<TSuccessOut, TFailure>> Bind<TInput, TSuccessIn, TSuccessOut, TFailure>(
    this Func<TInput, Result<TSuccessIn, TFailure>> twoTrackInputFunction,
    Func<TSuccessIn, Result<TSuccessOut, TFailure>> switchFunction)

// BindAsync — over a result
Task<Result<TSuccessOut, TFailure>> BindAsync<TSuccessIn, TSuccessOut, TFailure>(
    this Result<TSuccessIn, TFailure> twoTrackInput,
    Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> asyncSwitchFunction)

// BindAsync — over a task
Task<Result<TSuccessOut, TFailure>> BindAsync<TSuccessIn, TSuccessOut, TFailure>(
    this Task<Result<TSuccessIn, TFailure>> twoTrackInput,
    Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> switchFunction)

// BindAsync — composing a sync function with an async continuation
Func<TInput, Task<Result<TSuccessOut, TFailure>>> BindAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
    this Func<TInput, Result<TSuccessIn, TFailure>> left,
    Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> right)

// BindAsync — composing two async functions
Func<TInput, Task<Result<TSuccessOut, TFailure>>> BindAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
    this Func<TInput, Task<Result<TSuccessIn, TFailure>>> left,
    Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> right)

// BindFailure — Result
Result<TSuccess, TFailureOut> BindFailure<TSuccess, TFailureIn, TFailureOut>(
    this Result<TSuccess, TFailureIn> twoTrackInput,
    Func<TFailureIn, Result<TSuccess, TFailureOut>> switchFunction)

// BindFailure — result-producing function
Func<TInput, Result<TSuccess, TFailureOut>> BindFailure<TInput, TSuccess, TFailureIn, TFailureOut>(
    this Func<TInput, Result<TSuccess, TFailureIn>> twoTrackInputFunction,
    Func<TFailureIn, Result<TSuccess, TFailureOut>> switchFunction)

// BindFailureAsync — over a result
Task<Result<TSuccess, TFailureOut>> BindFailureAsync<TSuccess, TFailureIn, TFailureOut>(
    this Result<TSuccess, TFailureIn> twoTrackInput,
    Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> asyncSwitchFunction)

// BindFailureAsync — over a task
Task<Result<TSuccess, TFailureOut>> BindFailureAsync<TSuccess, TFailureIn, TFailureOut>(
    this Task<Result<TSuccess, TFailureIn>> twoTrackInput,
    Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> switchFunction)

// BindFailureAsync — composing a sync function with an async continuation
Func<TInput, Task<Result<TSuccess, TFailureOut>>> BindFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
    this Func<TInput, Result<TSuccess, TFailureIn>> left,
    Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> right)

// BindFailureAsync — composing two async functions
Func<TInput, Task<Result<TSuccess, TFailureOut>>> BindFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
    this Func<TInput, Task<Result<TSuccess, TFailureIn>>> left,
    Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> right)
```

## Map / MapFailure

`Map` transforms a success value with a plain function; `MapFailure` transforms a failure value. Neither can move a result to the other track.

```csharp
// Map — Result
Result<TSuccessOut, TFailure> Map<TSuccessIn, TSuccessOut, TFailure>(
    this Result<TSuccessIn, TFailure> twoTrackInput,
    Func<TSuccessIn, TSuccessOut> oneTrackFunction)

// Map — result-producing function
Func<TInput, Result<TSuccessOut, TFailure>> Map<TInput, TSuccessIn, TSuccessOut, TFailure>(
    this Func<TInput, Result<TSuccessIn, TFailure>> twoTrackInputFunction,
    Func<TSuccessIn, TSuccessOut> oneTrackFunction)

// MapAsync — over a result
Task<Result<TSuccessOut, TFailure>> MapAsync<TSuccessIn, TSuccessOut, TFailure>(
    this Result<TSuccessIn, TFailure> twoTrackInput,
    Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)

// MapAsync — over a task
Task<Result<TSuccessOut, TFailure>> MapAsync<TSuccessIn, TSuccessOut, TFailure>(
    this Task<Result<TSuccessIn, TFailure>> twoTrackInput,
    Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)

// MapAsync — composing a sync function with an async continuation
Func<TInput, Task<Result<TSuccessOut, TFailure>>> MapAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
    this Func<TInput, Result<TSuccessIn, TFailure>> left,
    Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)

// MapAsync — composing two async functions
Func<TInput, Task<Result<TSuccessOut, TFailure>>> MapAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
    this Func<TInput, Task<Result<TSuccessIn, TFailure>>> left,
    Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)

// MapFailure — Result
Result<TSuccess, TFailureOut> MapFailure<TSuccess, TFailureIn, TFailureOut>(
    this Result<TSuccess, TFailureIn> twoTrackInput,
    Func<TFailureIn, TFailureOut> oneTrackFunction)

// MapFailure — result-producing function
Func<TInput, Result<TSuccess, TFailureOut>> MapFailure<TInput, TSuccess, TFailureIn, TFailureOut>(
    this Func<TInput, Result<TSuccess, TFailureIn>> twoTrackInputFunction,
    Func<TFailureIn, TFailureOut> oneTrackFunction)

// MapFailureAsync — over a result
Task<Result<TSuccess, TFailureOut>> MapFailureAsync<TSuccess, TFailureIn, TFailureOut>(
    this Result<TSuccess, TFailureIn> twoTrackInput,
    Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)

// MapFailureAsync — over a task
Task<Result<TSuccess, TFailureOut>> MapFailureAsync<TSuccess, TFailureIn, TFailureOut>(
    this Task<Result<TSuccess, TFailureIn>> twoTrackInput,
    Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)

// MapFailureAsync — composing a sync function with an async continuation
Func<TInput, Task<Result<TSuccess, TFailureOut>>> MapFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
    this Func<TInput, Result<TSuccess, TFailureIn>> left,
    Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)

// MapFailureAsync — composing two async functions
Func<TInput, Task<Result<TSuccess, TFailureOut>>> MapFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
    this Func<TInput, Task<Result<TSuccess, TFailureIn>>> left,
    Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)
```

## Tee / TeeFailure

Side effects that observe a track and return the original result unchanged.

```csharp
// Tee — Result
Result<TSuccess, TFailure> Tee<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> input,
    Action<TSuccess> teeAction)

// Tee — result-producing function
Func<TInput, Result<TSuccess, TFailure>> Tee<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
    Action<TSuccess> teeAction)

// TeeAsync — over a result
Task<Result<TSuccess, TFailure>> TeeAsync<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> twoTrackInput,
    Func<TSuccess, Task> teeAction)

// TeeAsync — over a task
Task<Result<TSuccess, TFailure>> TeeAsync<TSuccess, TFailure>(
    this Task<Result<TSuccess, TFailure>> twoTrackInput,
    Func<TSuccess, Task> teeAction)

// TeeAsync — composing a sync function with an async action
Func<TInput, Task<Result<TSuccess, TFailure>>> TeeAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> left,
    Func<TSuccess, Task> teeAction)

// TeeAsync — composing an async function with an async action
Func<TInput, Task<Result<TSuccess, TFailure>>> TeeAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<Result<TSuccess, TFailure>>> left,
    Func<TSuccess, Task> teeAction)

// TeeFailure — Result
Result<TSuccess, TFailure> TeeFailure<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> input,
    Action<TFailure> teeAction)

// TeeFailure — result-producing function
Func<TInput, Result<TSuccess, TFailure>> TeeFailure<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
    Action<TFailure> teeAction)

// TeeFailureAsync — over a result
Task<Result<TSuccess, TFailure>> TeeFailureAsync<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> twoTrackInput,
    Func<TFailure, Task> teeAction)

// TeeFailureAsync — over a task
Task<Result<TSuccess, TFailure>> TeeFailureAsync<TSuccess, TFailure>(
    this Task<Result<TSuccess, TFailure>> twoTrackInput,
    Func<TFailure, Task> teeAction)

// TeeFailureAsync — composing a sync function with an async action
Func<TInput, Task<Result<TSuccess, TFailure>>> TeeFailureAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> left,
    Func<TFailure, Task> teeAction)

// TeeFailureAsync — composing an async function with an async action
Func<TInput, Task<Result<TSuccess, TFailure>>> TeeFailureAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<Result<TSuccess, TFailure>>> left,
    Func<TFailure, Task> teeAction)
```

## Handle / HandleAsync

Terminal side effects; the action for the result's track is invoked. Both actions are required — use `Tee`/`TeeFailure` for single-track side effects.

```csharp
// Handle — Result (returns void)
void Handle<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> twoTrackInput,
    Action<TSuccess> onSuccess,
    Action<TFailure> onFailure)

// Handle — result-producing function (returns an action)
Action<TInput> Handle<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
    Action<TSuccess> onSuccess,
    Action<TFailure> onFailure)

// HandleAsync — over a result
Task HandleAsync<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> twoTrackInput,
    Func<TSuccess, Task> onSuccess,
    Func<TFailure, Task> onFailure)

// HandleAsync — over a task
Task HandleAsync<TSuccess, TFailure>(
    this Task<Result<TSuccess, TFailure>> twoTrackInput,
    Func<TSuccess, Task> onSuccess,
    Func<TFailure, Task> onFailure)

// HandleAsync — composing a sync function with async actions
Func<TInput, Task> HandleAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> left,
    Func<TSuccess, Task> onSuccess,
    Func<TFailure, Task> onFailure)

// HandleAsync — composing an async function with async actions
Func<TInput, Task> HandleAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<Result<TSuccess, TFailure>>> left,
    Func<TSuccess, Task> onSuccess,
    Func<TFailure, Task> onFailure)
```

## Merge / MergeAsync

Collapses both tracks into one `TOutput` using a function per track.

```csharp
// Merge — Result
TOutput Merge<TSuccess, TFailure, TOutput>(
    this Result<TSuccess, TFailure> twoTrackInput,
    Func<TSuccess, TOutput> successFunc,
    Func<TFailure, TOutput> failureFunc)

// Merge — result-producing function
Func<TInput, TOutput> Merge<TInput, TSuccess, TFailure, TOutput>(
    this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
    Func<TSuccess, TOutput> successFunc,
    Func<TFailure, TOutput> failureFunc)

// MergeAsync — over a result
Task<TOutput> MergeAsync<TSuccess, TFailure, TOutput>(
    this Result<TSuccess, TFailure> twoTrackInput,
    Func<TSuccess, Task<TOutput>> successFunc,
    Func<TFailure, Task<TOutput>> failureFunc)

// MergeAsync — over a task
Task<TOutput> MergeAsync<TSuccess, TFailure, TOutput>(
    this Task<Result<TSuccess, TFailure>> twoTrackInput,
    Func<TSuccess, Task<TOutput>> successFunc,
    Func<TFailure, Task<TOutput>> failureFunc)

// MergeAsync — composing a sync function with async mappers
Func<TInput, Task<TOutput>> MergeAsync<TInput, TSuccess, TFailure, TOutput>(
    this Func<TInput, Result<TSuccess, TFailure>> left,
    Func<TSuccess, Task<TOutput>> successFunc,
    Func<TFailure, Task<TOutput>> failureFunc)

// MergeAsync — composing an async function with async mappers
Func<TInput, Task<TOutput>> MergeAsync<TInput, TSuccess, TFailure, TOutput>(
    this Func<TInput, Task<Result<TSuccess, TFailure>>> left,
    Func<TSuccess, Task<TOutput>> successFunc,
    Func<TFailure, Task<TOutput>> failureFunc)
```

## Lift / Switch

Wrap values and single-track functions on the success track.

```csharp
// Lift — value
Result<TSuccess, TFailure> Lift<TSuccess, TFailure>(this TSuccess input)

// Lift — function
Func<TInput, Result<TSuccess, TFailure>> Lift<TInput, TSuccess, TFailure>(
    this Func<TInput, TSuccess> func)

// LiftAsync — task
Task<Result<TSuccess, TFailure>> LiftAsync<TSuccess, TFailure>(this Task<TSuccess> input)

// LiftAsync — function
Func<TInput, Task<Result<TSuccess, TFailure>>> LiftAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<TSuccess>> func)

// Switch — value
Result<TSuccess, TFailure> Switch<TInput, TSuccess, TFailure>(
    this TInput input,
    Func<TInput, TSuccess> oneTrackFunction)

// Switch — function
Func<TInput, Result<TSuccess, TFailure>> Switch<TInput, TSuccess, TFailure>(
    this Func<TInput, TSuccess> func)

// SwitchAsync — value
Task<Result<TSuccess, TFailure>> SwitchAsync<TInput, TSuccess, TFailure>(
    this TInput input,
    Func<TInput, Task<TSuccess>> oneTrackFunction)

// SwitchAsync — function
Func<TInput, Task<Result<TSuccess, TFailure>>> SwitchAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<TSuccess>> func)
```

`Lift` wraps the value as-is; `Switch` applies the function first, then wraps its output. Their function forms are equivalent. Lifting a value is a tidy way to start a full pipeline: `order.Lift<Order, OrderError>().Bind(Validate).BindAsync(ChargeAsync)`.

## Try / TryBind (extensions)

Convert thrown exceptions into failures. Unlike the railway operations, these catch; `OperationCanceledException` always propagates.

```csharp
// Try — wraps a plain function
Func<TInput, Result<TSuccess, TFailure>> Try<TInput, TSuccess, TFailure>(
    this Func<TInput, TSuccess> func,
    Func<Exception, TFailure> onException)

// TryAsync — wraps an async plain function
Func<TInput, Task<Result<TSuccess, TFailure>>> TryAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<TSuccess>> func,
    Func<Exception, TFailure> onException)

// TryBind — wraps a result-producing function
Func<TInput, Result<TSuccess, TFailure>> TryBind<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> func,
    Func<Exception, TFailure> onException)

// TryBindAsync — wraps an async result-producing function
Func<TInput, Task<Result<TSuccess, TFailure>>> TryBindAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Task<Result<TSuccess, TFailure>>> func,
    Func<Exception, TFailure> onException)
```

## ToAsync

```csharp
// Wrap a result
Task<Result<TSuccess, TFailure>> ToAsync<TSuccess, TFailure>(
    this Result<TSuccess, TFailure> twoTrackInput)

// Adapt a result-producing function
Func<TInput, Task<Result<TSuccess, TFailure>>> ToAsync<TInput, TSuccess, TFailure>(
    this Func<TInput, Result<TSuccess, TFailure>> twoTrackFunction)
```

Adapted functions run synchronously when invoked; exceptions they throw are thrown synchronously, and the returned task is already completed.
