# ROP

![NuGet Version](https://img.shields.io/nuget/vpre/EdCourtenay.ROP)

ROP is a C# library for composing operations that can succeed or fail. It is inspired by Scott Wlaschin's [Railway Oriented Programming talk](https://fsharpforfunandprofit.com/rop/) and [blog post](https://fsharpforfunandprofit.com/posts/recipe-part2/).

A `Result<TSuccess, TFailure>` carries a value on either the success or failure track. Operations composed with `Bind` run on success; a failure bypasses subsequent operations and is passed along unchanged. This makes the happy path readable without discarding expected errors.

## Getting started

The solution targets `net11.0`. Install a .NET SDK compatible with the version and roll-forward settings in `global.json`, then from the repository root run:

```shell
dotnet build ROP.slnx
dotnet test ROP.slnx
```

Add the [EdCourtenay.ROP NuGet package](https://www.nuget.org/packages/EdCourtenay.ROP) to your project, or reference `src/ROP/ROP.csproj` directly, and import the `EdCourtenay.ROP` namespace:

```shell
dotnet add package EdCourtenay.ROP
```

## Usage

Return either a success or a failure value from an operation, then chain operations with `Bind`:

```csharp
using EdCourtenay.ROP;

Func<int, Result<int, string>> CheckMinimum =
    value => value < 5 ? "Number too small" : value;

Func<int, Result<int, string>> CheckMaximum =
    value => value > 10 ? "Number too large" : value;

var input = 11;

var check = CheckMinimum
    .Bind(CheckMaximum)
    .Map(value => value * 2);

var result = check(input);

switch (result) {
    case int success:
        Console.WriteLine(success);    
        break;

    case string failure:
        Console.WriteLine($"Failed: {failure}");
        break;
}
```

For `7`, the result is `14`. For a value below `5`, `CheckMaximum` and `Map` are skipped and the error is handled instead.

### Operations

- `Bind` chains a success value to an operation returning another `Result` with the same failure type.
- `Map` transforms a success value with a function that does not return a `Result`.
- `MapFailure` transforms a failure value; `BindFailure` chains a failure to an operation that may replace the failure or recover to a success. Both may change the failure type.
- `Lift` wraps a value as a success; `Switch` applies a function and wraps its output as a success.
- `Tee` and `TeeFailure` perform side effects on the respective track and return the original result.
- `Handle` invokes an action for the applicable track; both actions are required. Use `Tee` and `TeeFailure` for single-track side effects. `Merge` maps both tracks to a common output type.
- `Try` runs a function and converts a thrown exception into a failure via a converter; `TryBind` wraps a result-producing function the same way, and `TryAsync` and `TryBindAsync` do the same for asynchronous functions. `OperationCanceledException` is never converted and propagates.
- Every operation also has an asynchronous form — `BindAsync`, `BindFailureAsync`, `MapAsync`, `MapFailureAsync`, `TeeAsync`, `TeeFailureAsync`, `LiftAsync`, `SwitchAsync`, `HandleAsync` and `MergeAsync` — accepting asynchronous continuations. `ToAsync` wraps a synchronous result or result-producing function in a task.

Every operation also has an overload for composing result-producing functions before supplying their input, and each asynchronous form is available over results, tasks and result-producing functions. Apart from `Try` and `TryBind`, these helpers do not convert thrown exceptions or task faults into failure values.

**Migrating from 1.x:** `Handle` and `HandleAsync` require both track actions. Calls that omitted the failure action should use `Tee`/`TeeFailure` (or `TeeAsync`/`TeeFailureAsync`) for single-track side effects, or pass an explicit failure action.

### Invalid results

A result must be created from one of its cases. A default-initialised value, a null reference, or a null value of a nullable value type belongs to neither track: `IsValid` reports `false` for it and every operation throws `ArgumentOutOfRangeException`.

### Choosing track types

The success and failure types must differ (`ROP0001` enforces this). Where one track type is implicitly convertible to the other (`ROP0003` warns), the most specific conversion wins: `Result<object, string> result = "text"` and `Result<long, int> result = 5` both select the failure track, so prefer unrelated types. The union stores its active case as an `object`, so value-type tracks are boxed.

### Analyzer

The package ships an analyzer with three rules:

- `ROP0001` (**error**) — `Result<TSuccess, TFailure>` uses the same type for both tracks, so a value cannot be told apart from an error.
- `ROP0002` (**warning**) — a result is default-initialised with `default`, `default(Result<,>)`, `new Result<,>()` or `new()`, creating a value that matches neither track.
- `ROP0003` (**warning**) — one track type is implicitly convertible to the other, so a value can silently bind to the more specific track.

```csharp
Result<int, int> invalid = 1; // ROP0001
```

Each rule's severity can be changed or the rule suppressed per project with `dotnet_diagnostic.<rule>.severity` in `.editorconfig`, for example `dotnet_diagnostic.ROP0002.severity = error`.

### Agent skill

The package ships an [agent skill](https://agentskills.io) at `skills/edcourtenay-rop` so coding agents can use the library correctly. Skill tooling that reads packages — `dotnet-package-skills`, `nuget-skills`, `agentskills-cli` — can install it into a repository. Alternatively, building a project that references the package copies the skill into `.agents/skills/edcourtenay-rop` and `.claude/skills/edcourtenay-rop` automatically. Opt out with `<EdCourtenayROPAgentSkill>false</EdCourtenayROPAgentSkill>` (or the shared `<EnableEmbeddedAgentSkills>false</EnableEmbeddedAgentSkills>`), and choose destinations with `EdCourtenayROPAgentSkillDestination` items.

## Solution projects

- `src/ROP` — the result type and railway composition extensions.
- `skills/edcourtenay-rop` — the agent skill shipped inside the package (its eval cases are kept here too; they are not packed).
- `src/ROP.Analyzers` — the Roslyn analyzer enforcing distinct `Result` tracks, packed into the `ROP` package.
- `src/ROP.Example` — an ASP.NET Core transfer API demonstrating validation, side effects, chaining, exception handling with `Try` and merging results into HTTP responses. Run it with `dotnet run --project src/ROP.Example`; see `ROP.Example.http` for sample requests.
- `test/ROP.Tests` — tests for the library.
- `test/ROP.Example.Tests` — tests for the example application.
- `test/ROP.Analyzers.Tests` — tests for the analyzer.