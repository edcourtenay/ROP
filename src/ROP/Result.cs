using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>A value that is either a success of type <typeparamref name="TSuccess"/> or a failure of type <typeparamref name="TFailure"/>.</summary>
/// <typeparam name="TSuccess">The success type.</typeparam>
/// <typeparam name="TFailure">The failure type.</typeparam>
/// <remarks>A result must be created from one of its cases. A default-initialised value, a null reference, or a null
/// value of a nullable value type matches neither case; <see cref="IsValid"/> reports <see langword="false"/> for such
/// a value and every operation throws <see cref="System.ArgumentOutOfRangeException"/>.</remarks>
public union Result<TSuccess, TFailure>(TSuccess, TFailure)
{
    /// <summary>Whether the result was created from one of its two cases.</summary>
    public bool IsValid => Value is not null;

    /// <summary>Returns the success value, the failure value, or a marker for an uninitialised result.</summary>
    public override string ToString() => Value switch
    {
        TSuccess success => $"Success: {success}",
        TFailure failure => $"Failure: {failure}",
        _ => "(uninitialised)"
    };
}

/// <summary>Runs functions that may throw, converting thrown exceptions into failures.</summary>
/// <remarks>Unlike the railway operations, <c>Try</c> and <c>TryAsync</c> convert thrown exceptions into failures
/// using a supplied converter. <see cref="System.OperationCanceledException"/> is never converted and propagates
/// to the caller.</remarks>
public static class Result
{
    /// <summary>Runs a function and converts a thrown exception into a failure.</summary>
    /// <typeparam name="TSuccess">The success type produced by the function.</typeparam>
    /// <typeparam name="TFailure">The failure type produced by the converter.</typeparam>
    /// <param name="func">The function to run.</param>
    /// <param name="onException">The converter invoked with a thrown exception.</param>
    /// <returns>A success containing the function's output, or the converter's failure.</returns>
    /// <exception cref="System.OperationCanceledException">The function threw an <see cref="System.OperationCanceledException"/>.</exception>
    /// <example><code>var result = Result.Try(() =&gt; int.Parse("12"), error =&gt; error.Message);</code></example>
    public static Result<TSuccess, TFailure> Try<TSuccess, TFailure>(Func<TSuccess> func, Func<Exception, TFailure> onException)
    {
        try
        {
            return func();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return onException(exception);
        }
    }

    /// <summary>Runs an asynchronous function and converts a thrown exception or task fault into a failure.</summary>
    /// <typeparam name="TSuccess">The success type produced by the function.</typeparam>
    /// <typeparam name="TFailure">The failure type produced by the converter.</typeparam>
    /// <param name="func">The asynchronous function to run.</param>
    /// <param name="onException">The converter invoked with a thrown exception or task fault.</param>
    /// <returns>A success containing the function's output, or the converter's failure.</returns>
    /// <exception cref="System.OperationCanceledException">The function threw an <see cref="System.OperationCanceledException"/> or its task was cancelled.</exception>
    /// <example><code>var result = await Result.TryAsync(() =&gt; File.ReadAllTextAsync("data.txt"), error =&gt; error.Message);</code></example>
    public static async Task<Result<TSuccess, TFailure>> TryAsync<TSuccess, TFailure>(Func<Task<TSuccess>> func, Func<Exception, TFailure> onException)
    {
        try
        {
            return await func().ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return onException(exception);
        }
    }
}