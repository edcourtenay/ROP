using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Maps either track of a result to a common output type.</summary>
/// <remarks>Exceptions thrown by supplied functions propagate to the caller; they are not converted to failure results.</remarks>
public static class MergeExtensions
{
    /// <summary>Maps either track of a result to a common output type.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <typeparam name="TOutput">The common output type.</typeparam>
    /// <param name="twoTrackInput">The result to merge.</param>
    /// <param name="successFunc">The function invoked on success.</param>
    /// <param name="failureFunc">The function invoked on failure.</param>
    /// <returns>The output of the function for the result's track.</returns>
    /// <example><code>Result&lt;int, string&gt; result = 5;
    /// string message = result.Merge(x =&gt; x.ToString(), error =&gt; error);</code></example>
    public static TOutput Merge<TSuccess, TFailure, TOutput>(this Result<TSuccess, TFailure> twoTrackInput, Func<TSuccess, TOutput> successFunc,
        Func<TFailure, TOutput> failureFunc)
    {
        return twoTrackInput switch
        {
            TSuccess success => successFunc(success),
            TFailure failure => failureFunc(failure),
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput), twoTrackInput, null)
        };
    }

    /// <summary>Composes a result-producing function with functions that map either track to a common output.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <typeparam name="TOutput">The common output type.</typeparam>
    /// <param name="twoTrackInputFunction">The result-producing function.</param>
    /// <param name="successFunc">The function invoked on success.</param>
    /// <param name="failureFunc">The function invoked on failure.</param>
    /// <returns>A function that evaluates the input and merges its result into one output.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var describe = first.Merge(x =&gt; x.ToString(), error =&gt; error);
    /// string message = describe(5);</code></example>
    public static Func<TInput, TOutput> Merge<TInput, TSuccess, TFailure, TOutput>(this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
        Func<TSuccess, TOutput> successFunc, Func<TFailure, TOutput> failureFunc)
    {
        return input => twoTrackInputFunction(input).Merge(successFunc, failureFunc);
    }

    /// <summary>Composes an asynchronous result-producing function with functions that map either track to a common output.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called; the function for its track is then awaited.</remarks>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <typeparam name="TOutput">The common output type.</typeparam>
    /// <param name="left">The asynchronous result-producing function.</param>
    /// <param name="successFunc">The asynchronous function invoked on success.</param>
    /// <param name="failureFunc">The asynchronous function invoked on failure.</param>
    /// <returns>A function that evaluates the input and merges its result into one output.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x);
    /// var describe = first.MergeAsync(x =&gt; Task.FromResult(x.ToString()), error =&gt; Task.FromResult(error));
    /// string message = await describe(5);
    /// </code></example>
    public static Func<TInput, Task<TOutput>> MergeAsync<TInput, TSuccess, TFailure, TOutput>(this Func<TInput, Task<Result<TSuccess, TFailure>>> left,
        Func<TSuccess, Task<TOutput>> successFunc, Func<TFailure, Task<TOutput>> failureFunc)
    {
        return input => left.Invoke(input).MergeAsync(successFunc, failureFunc);
    }

    /// <summary>Asynchronously maps either track of a task containing a result to a common output type.</summary>
    /// <remarks>After the input task completes, the function for its track is awaited. Task faults and cancellation
    /// propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <typeparam name="TOutput">The common output type.</typeparam>
    /// <param name="twoTrackInput">The task containing the result to merge.</param>
    /// <param name="successFunc">The asynchronous function invoked on success.</param>
    /// <param name="failureFunc">The asynchronous function invoked on failure.</param>
    /// <returns>A task containing the output of the function for the result's track.</returns>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;(5);
    /// string message = await input.MergeAsync(x =&gt; Task.FromResult(x.ToString()), error =&gt; Task.FromResult(error));
    /// </code></example>
    public static async Task<TOutput> MergeAsync<TSuccess, TFailure, TOutput>(this Task<Result<TSuccess, TFailure>> twoTrackInput,
        Func<TSuccess, Task<TOutput>> successFunc, Func<TFailure, Task<TOutput>> failureFunc)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        return result switch
        {
            TSuccess success => await successFunc(success).ConfigureAwait(false),
            TFailure failure => await failureFunc(failure).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput))
        };
    }

    /// <summary>Composes a synchronous result-producing function with asynchronous functions that map either track to a common output.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called; the function for its track is then awaited.</remarks>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <typeparam name="TOutput">The common output type.</typeparam>
    /// <param name="left">The synchronous result-producing function.</param>
    /// <param name="successFunc">The asynchronous function invoked on success.</param>
    /// <param name="failureFunc">The asynchronous function invoked on failure.</param>
    /// <returns>A function that evaluates the input and merges its result into one output.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var describe = first.MergeAsync(x =&gt; Task.FromResult(x.ToString()), error =&gt; Task.FromResult(error));
    /// string message = await describe(5);
    /// </code></example>
    public static Func<TInput, Task<TOutput>> MergeAsync<TInput, TSuccess, TFailure, TOutput>(this Func<TInput, Result<TSuccess, TFailure>> left,
        Func<TSuccess, Task<TOutput>> successFunc, Func<TFailure, Task<TOutput>> failureFunc)
    {
        return input => left.Invoke(input).MergeAsync(successFunc, failureFunc);
    }

    /// <summary>Asynchronously maps either track of a result to a common output type.</summary>
    /// <remarks>The function for the result's track is awaited. Faults and cancellation from that function's task
    /// propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <typeparam name="TOutput">The common output type.</typeparam>
    /// <param name="twoTrackInput">The result to merge.</param>
    /// <param name="successFunc">The asynchronous function invoked on success.</param>
    /// <param name="failureFunc">The asynchronous function invoked on failure.</param>
    /// <returns>A task containing the output of the function for the result's track.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; result = 5;
    /// string message = await result.MergeAsync(x =&gt; Task.FromResult(x.ToString()), error =&gt; Task.FromResult(error));
    /// </code></example>
    public static Task<TOutput> MergeAsync<TSuccess, TFailure, TOutput>(this Result<TSuccess, TFailure> twoTrackInput,
        Func<TSuccess, Task<TOutput>> successFunc, Func<TFailure, Task<TOutput>> failureFunc)
    {
        return twoTrackInput.ToAsync().MergeAsync(successFunc, failureFunc);
    }
}