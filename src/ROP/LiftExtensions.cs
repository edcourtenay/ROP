using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Wraps values and single-track functions as successful results.</summary>
/// <remarks>Exceptions thrown by supplied functions propagate to the caller; they are not converted to failure results.</remarks>
public static class LiftExtensions
{
    /// <summary>Wraps a value on the success track.</summary>
    /// <typeparam name="TSuccess">The value's type.</typeparam>
    /// <typeparam name="TFailure">The failure type of the result.</typeparam>
    /// <param name="input">The value to wrap.</param>
    /// <returns>A success result containing the input.</returns>
    /// <example><code>Result&lt;int, string&gt; result = 5.Lift&lt;int, string&gt;();</code></example>
    public static Result<TSuccess, TFailure> Lift<TSuccess, TFailure>(this TSuccess input)
    {
        return input.Switch<TSuccess, TSuccess, TFailure>(x => x);
    }

    /// <summary>Converts a single-track function into one that wraps each output as a success.</summary>
    /// <remarks>Equivalent to <c>Switch</c> on the same function; provided so the function form matches the value form.</remarks>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The function's output and result success type.</typeparam>
    /// <typeparam name="TFailure">The failure type of the result.</typeparam>
    /// <param name="func">The single-track function to wrap.</param>
    /// <returns>A function that returns a success result for each output.</returns>
    /// <example><code>Func&lt;int, int&gt; doubleValue = x =&gt; x * 2;
    /// var lifted = doubleValue.Lift&lt;int, int, string&gt;();
    /// var result = lifted(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> Lift<TInput, TSuccess, TFailure>(this Func<TInput, TSuccess> func)
    {
        return input => func(input).Lift<TSuccess, TFailure>();
    }

    /// <summary>Wraps an asynchronous value on the success track.</summary>
    /// <remarks>After the input task completes, its value is wrapped as a success. Task faults and cancellation
    /// propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The value's type.</typeparam>
    /// <typeparam name="TFailure">The failure type of the result.</typeparam>
    /// <param name="input">The task containing the value to wrap.</param>
    /// <returns>A task containing a success result with the input.</returns>
    /// <example><code>
    /// var result = await Task.FromResult(5).LiftAsync&lt;int, string&gt;();
    /// </code></example>
    public static async Task<Result<TSuccess, TFailure>> LiftAsync<TSuccess, TFailure>(this Task<TSuccess> input)
    {
        return (await input.ConfigureAwait(false)).Lift<TSuccess, TFailure>();
    }

    /// <summary>Converts an asynchronous single-track function into one that wraps each output as a success.</summary>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The function's output and result success type.</typeparam>
    /// <typeparam name="TFailure">The failure type of the result.</typeparam>
    /// <param name="func">The asynchronous single-track function to wrap.</param>
    /// <returns>A function that returns an asynchronous success result for each output.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;int&gt;&gt; doubleValue = x =&gt; Task.FromResult(x * 2);
    /// var lifted = doubleValue.LiftAsync&lt;int, int, string&gt;();
    /// var result = await lifted(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> LiftAsync<TInput, TSuccess, TFailure>(this Func<TInput, Task<TSuccess>> func)
    {
        return input => func(input).LiftAsync<TSuccess, TFailure>();
    }
}