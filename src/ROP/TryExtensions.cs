using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Wraps functions so that thrown exceptions become failures.</summary>
/// <remarks>Exceptions are converted with the supplied converter; <see cref="OperationCanceledException"/> is never
/// converted and propagates to the caller.</remarks>
public static class TryExtensions
{
    /// <summary>Converts a single-track function into one that converts a thrown exception into a failure.</summary>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The function's output and result success type.</typeparam>
    /// <typeparam name="TFailure">The failure type produced by the converter.</typeparam>
    /// <param name="func">The single-track function to wrap.</param>
    /// <param name="onException">The converter invoked with a thrown exception.</param>
    /// <returns>A function that returns the function's output as a success or the converter's failure.</returns>
    /// <example><code>Func&lt;string, int&gt; parse = int.Parse;
    /// var safeParse = parse.Try(error =&gt; error.Message);
    /// var result = safeParse("12");</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> Try<TInput, TSuccess, TFailure>(this Func<TInput, TSuccess> func,
        Func<Exception, TFailure> onException)
    {
        return input => Result.Try(() => func(input), onException);
    }

    /// <summary>Converts an asynchronous single-track function into one that converts a thrown exception or task fault into a failure.</summary>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The function's output and result success type.</typeparam>
    /// <typeparam name="TFailure">The failure type produced by the converter.</typeparam>
    /// <param name="func">The asynchronous single-track function to wrap.</param>
    /// <param name="onException">The converter invoked with a thrown exception or task fault.</param>
    /// <returns>A function that returns the function's output as a success or the converter's failure.</returns>
    /// <example><code>Func&lt;string, Task&lt;int&gt;&gt; parseAsync = value =&gt; Task.FromResult(int.Parse(value));
    /// var safeParse = parseAsync.TryAsync(error =&gt; error.Message);
    /// var result = await safeParse("12");</code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> TryAsync<TInput, TSuccess, TFailure>(this Func<TInput, Task<TSuccess>> func,
        Func<Exception, TFailure> onException)
    {
        return input => Result.TryAsync(() => func(input), onException);
    }

    /// <summary>Wraps a result-producing function so that a thrown exception becomes a failure.</summary>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The result's success type.</typeparam>
    /// <typeparam name="TFailure">The result's failure and converter output type.</typeparam>
    /// <param name="func">The result-producing function to wrap.</param>
    /// <param name="onException">The converter invoked with a thrown exception.</param>
    /// <returns>A function that returns the function's result or the converter's failure.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; step = _ =&gt; throw new InvalidOperationException("boom");
    /// var safeStep = step.TryBind(error =&gt; error.Message);
    /// var result = safeStep(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> TryBind<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> func,
        Func<Exception, TFailure> onException)
    {
        return input =>
        {
            try
            {
                return func(input);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return onException(exception);
            }
        };
    }

    /// <summary>Wraps an asynchronous result-producing function so that a thrown exception or task fault becomes a failure.</summary>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The result's success type.</typeparam>
    /// <typeparam name="TFailure">The result's failure and converter output type.</typeparam>
    /// <param name="func">The asynchronous result-producing function to wrap.</param>
    /// <param name="onException">The converter invoked with a thrown exception or task fault.</param>
    /// <returns>A function that returns the function's result or the converter's failure.</returns>
    /// <example><code>Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; step = _ =&gt; Task.FromException&lt;Result&lt;int, string&gt;&gt;(new InvalidOperationException("boom"));
    /// var safeStep = step.TryBindAsync(error =&gt; error.Message);
    /// var result = await safeStep(5);</code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> TryBindAsync<TInput, TSuccess, TFailure>(this Func<TInput, Task<Result<TSuccess, TFailure>>> func,
        Func<Exception, TFailure> onException)
    {
        return async input =>
        {
            try
            {
                return await func(input).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return onException(exception);
            }
        };
    }
}