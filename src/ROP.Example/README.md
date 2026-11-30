# ROP.Example

A minimal ASP.NET Core API that demonstrates the [Railway-Oriented Programming (ROP)](https://enterprisecraftsmanship.com/posts/functional-programming-principles-railway-oriented/) style provided by the `EdCourtenay.ROP` library, using a toy bank-transfer workflow.

## Running the example

```bash
dotnet run --project src/ROP.Example
```

The `http` launch profile opens [http://localhost:5171/scalar](http://localhost:5171/scalar) in your browser — a Scalar UI generated from the OpenAPI document served at `/openapi/v1.json`.

## The endpoint

`POST /api/transfer` accepts a JSON body:

```json
{
  "accountFrom": "12345678",
  "accountTo": "12445690",
  "transferAmount": 56.0,
  "reference": "Example transfer"
}
```

On success it returns `200 OK` with a `TransferResponse`:

```json
{
  "fromAccount": "12345678",
  "toAccount": "12445690",
  "transferAmount": 56.0,
  "ringfenceReference": "a1b2c3..."
}
```

On failure it returns `400 Bad Request` with a `ProblemDetails` body describing what went wrong.

## The pipeline

The whole transfer is expressed as a single composed function chain in `Program.cs`:

```csharp
validationService.ValidateRequest(request)
    .Tee(_ => app.Logger.LogInformation("Accounts validated"))
    .Bind(transferService.CheckSufficientFunds)
    .Bind(transferService.RingfenceSourceAmount)
    .Bind(transferService.TransferRingfencedAmount)
    .TeeFailure(error => app.Logger.LogWarning("Transfer failed: {Error}", error))
    .Map(r => new TransferResponse(r.FromAccount, r.ToAccount, r.TransferAmount, r.RingfenceReference))
    .MapFailure(error => new ProblemDetails { ... })
    .Merge(Results.Ok, Results.BadRequest);
```

Each step takes the previous `Result<TSuccess, TFailure>` and returns a new one:

| Step | Method | What it does |
| --- | --- | --- |
| Validate request | `Tee` / `Bind` | Confirms both accounts exist and the amount is positive (`ValidationService`) |
| Check sufficient funds | `Bind` | Rejects the transfer if the source balance is too low (`TransferService.CheckSufficientFunds`) |
| Ringfence the amount | `Bind` | Reserves the funds and issues a ringfence reference (`TransferService.RingfenceSourceAmount`) |
| Transfer the amount | `Bind` / `Try` | Moves the funds between accounts; a thrown service exception becomes `TransferNetworkFailure` via `Result.Try` (`TransferService.TransferRingfencedAmount`) |
| Log outcomes | `Tee` / `TeeFailure` | Side effects that observe the success/failure value without changing it |
| Shape the response | `Map` / `MapFailure` | Converts the domain result/error into HTTP-facing DTOs |
| Finalise | `Merge` | Collapses success and failure branches into a single `IResult` |

The key idea: `Bind` short-circuits. Once any step returns a failure, subsequent `Bind` steps are skipped and the failure flows straight through to `MapFailure`/`Merge`, so there is no nested `if`/`try` nesting anywhere. The one call that can throw — `AccountService.TransferFunds` — is converted inside its stage with `Result.Try`.

### The Try stage

`TransferRingfencedAmount` wraps the call to `AccountService.TransferFunds` with `Result.Try`, so a thrown exception joins the failure track instead of escaping the pipeline:

```csharp
return Result.Try<bool, TransferError>(() => _accountService.TransferFunds(accountFrom, accountTo, transferAmount),
        _ => new TransferError.TransferNetworkFailure(ringfenceReference))
    .Map(_ => new TransferResult(accountFrom, accountTo, transferAmount, ...));
```

The converter turns any thrown exception into a `TransferNetworkFailure`; on success, `Map` shapes the transfer outcome into a `TransferResult`. `Try` converts every exception except `OperationCanceledException`, which always propagates to the caller.

## Services

- **`AccountService`** — an in-memory `ConcurrentDictionary` of accounts. Unseen accounts start with a balance of 200. It also hosts the magic-prefix behaviour described below.
- **`ValidationService`** — validates the `AccountFrom` and `AccountTo` fields and that `TransferAmount` is positive, returning `TransferError.AccountNotRecognised` for unknown accounts or `TransferError.InvalidTransferAmount` for a non-positive amount.
- **`TransferService`** — checks funds, ringfences, and performs the transfer, mapping failures onto typed `TransferError` values. The transfer call is wrapped with `Result.Try`, so an exception thrown by the account service becomes a `TransferNetworkFailure`.

## Magic account prefixes

The first character of an account number deterministically triggers failure scenarios so you can exercise every branch of the pipeline. Accounts starting with any other digit succeed (assuming sufficient funds).

| Prefix | Stage affected | Outcome |
| --- | --- | --- |
| `7` | Validation (`AccountService.AccountExists`) | Account reported as not recognised → `AccountNotRecognised` |
| `8` | Ringfencing (`TransferService.RingfenceSourceAmount`) | Ringfence times out → `RingfenceTimeout` |
| `4` | Transfer (`AccountService.TransferFunds`) | Throws `HttpRequestException`; `Result.Try` converts it → `TransferNetworkFailure` |
| any other | — | Transfer succeeds (subject to a balance of 200 or more) |

Examples:

```json
{ "accountFrom": "71234567", "accountTo": "12345678", "transferAmount": 10 }
```

→ `400` with `"AccountFrom 71234567 not recognised"`.

```json
{ "accountFrom": "81234567", "accountTo": "12345678", "transferAmount": 10 }
```

→ `400` with `"Service timed out while attempting to ringfence 10 from account 81234567"`.

```json
{ "accountFrom": "41234567", "accountTo": "12345678", "transferAmount": 10 }
```

→ `400` with `"Network failure while attempting to fulfill ringfence <reference>"`.

Note that validation failures win over later stages: if `accountFrom` starts with `7`, the pipeline never reaches the ringfence or transfer steps. The `InsufficientFunds` error can be triggered without any prefix by simply requesting a `transferAmount` greater than the source account's balance, and a non-positive `transferAmount` fails validation with `InvalidTransferAmount`.

## Errors

All failures are modelled as a closed hierarchy of discriminated-union-style records (`TransferError` in `Models/TransferError.cs`):

- `AccountNotRecognised(AccountField, Account)`
- `InvalidTransferAmount(Amount)`
- `InsufficientFunds`
- `RingfenceTimeout(Amount, Account)`
- `TransferNetworkFailure(RingfenceReference)`

`TransferRingfencedAmount` demonstrates `Result.Try`: an `HttpRequestException` thrown by `AccountService.TransferFunds` for the `4` prefix is converted into a `TransferNetworkFailure` instead of escaping the pipeline. Exceptions thrown by the other steps are not converted and propagate to the caller.
