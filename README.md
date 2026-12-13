# Redakas.Results

Result types as C# 15 unions, with no package dependencies. Needs .NET 11.

```csharp
public static Result<Money> Create(decimal amount, Currency currency)
{
    if (amount < 0)
    {
        return Result.Invalid("An amount can't be negative.");   // an Error converts to any result
    }
    return new Money(amount, currency);                          // so does the value
}
```

| Type | What it is |
|---|---|
| `union Result<T>(T, Error)` | the outcome of an operation that returns a `T` |
| `union Result(Success, Error)` | the outcome of one that returns nothing; `Result.Success` is its one success |
| `Error` | a sealed record: a `Description` written for people, and an `ErrorType`; equal when both are |
| `ErrorType` | `Invalid`, `Unauthorized`, `Forbidden`, `NotFound`, `Conflict`, `PreconditionFailed`, `Unavailable`, `Unexpected` |

Errors are made with the factory named for their type: `Result.NotFound("No such list.")`. Keep
the ones you reuse as values (`public static readonly Error NotFound = Result.NotFound("…");`) and
return them as they are; tests then compare the error itself.

## Reading a result

```csharp
var created = Money.Create(amount, currency);
if (!created.IsSuccess)
{
    return created.Error;          // pass the failure on
}
var money = created.GetValue();    // the typed value: a union's own Value is an object

// or match it exhaustively
return created switch
{
    Money value => Ok(value),
    Error error => Problem(error),
};
```

- `IsSuccess` is annotated `[MemberNotNullWhen(false, nameof(Error))]`, so the compiler knows
  `Error` is set on failure.
- A `default` result holds no case: `IsSuccess`, `Error` and `GetValue()` throw for it, so an empty
  result can never pass for a failure.
- A `switch` over a result needs a `null => throw …` arm (CS8655): a union's `default` holds no
  case.
- `ErrorType` is meant to be mapped with a `switch` that has no discard arm. Make CS8509 an error
  in that project (`<WarningsAsErrors>$(WarningsAsErrors);CS8509</WarningsAsErrors>`), so a member
  added later fails the build instead of answering 500, and turn CS8524 (unnamed values such as
  `(ErrorType)42`, which only a cast makes) off for that one file in `.editorconfig`.

## JSON

`Result<T>` carries `[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]`, so
System.Text.Json writes the case it holds and reads it back by its shape. A cache that stores JSON
(HybridCache) round-trips it with no serializer of its own. A value whose root properties are named
like `Error`'s (`Description`, `Type`) can't be told apart from an error: check that for every type
you cache.

## Why unions

Copied from Cartly, where it replaced Ardalis.Result (Cartly's ADR 040, "Results as C# union
types"): an error is a named value instead of a status and loose strings, a failure can't be read
as a value, and the language now has the construct, so it needs no library. That ADR is also the
outcome of the result spike this repository's plan called for.

Copied from Cartly at `24db868`.
