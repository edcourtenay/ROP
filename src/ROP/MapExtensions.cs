using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Transforms the success or failure value of a result.</summary>
/// <remarks>Exceptions thrown by supplied functions propagate to the caller; they are not converted to failure results.</remarks>
public static class MapExtensions
{
    /// <summary>Transforms a success value with a single-track function, passing failures through unchanged.</summary>
    /// <typeparam name="TSuccessIn">The input success type.</typeparam>
    /// <typeparam name="TSuccessOut">The transformed success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to transform.</param>
    /// <param name="oneTrackFunction">The function invoked for a success.</param>
    /// <returns>A result containing the transformed success or the original failure.</returns>
    /// <example><code>Result&lt;int, string&gt; result = 5;
    /// var doubled = result.Map(x =&gt; x * 2);</code></example>
    public static Result<TSuccessOut, TFailure> Map<TSuccessIn, TSuccessOut, TFailure>(this Result<TSuccessIn, TFailure> twoTrackInput, Func<TSuccessIn, TSuccessOut> oneTrackFunction)
    {
        return twoTrackInput switch
        {
            TSuccessIn success => oneTrackFunction(success),
            TFailure failure => failure,
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput), twoTrackInput, null)
        };
    }

    /// <summary>Composes a result-producing function with a transformation of its success value.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccessIn">The original success type.</typeparam>
    /// <typeparam name="TSuccessOut">The transformed success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The result-producing function.</param>
    /// <param name="oneTrackFunction">The transformation invoked on success.</param>
    /// <returns>A function that transforms successes and passes failures through.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.Map(x =&gt; x * 2);
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccessOut, TFailure>> Map<TInput, TSuccessIn, TSuccessOut, TFailure>(this Func<TInput, Result<TSuccessIn, TFailure>> twoTrackInputFunction,
        Func<TSuccessIn, TSuccessOut> oneTrackFunction)
    {
        return input => twoTrackInputFunction(input).Map(oneTrackFunction);
    }

    /// <summary>Transforms a failure value with a single-track function, passing successes through unchanged.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The input failure type.</typeparam>
    /// <typeparam name="TFailureOut">The transformed failure type.</typeparam>
    /// <param name="twoTrackInput">The result to transform.</param>
    /// <param name="oneTrackFunction">The function invoked for a failure.</param>
    /// <returns>A result containing the original success or the transformed failure.</returns>
    /// <example><code>Result&lt;int, string&gt; result = "invalid";
    /// var wrapped = result.MapFailure(error =&gt; error.Length);</code></example>
    public static Result<TSuccess, TFailureOut> MapFailure<TSuccess, TFailureIn, TFailureOut>(this Result<TSuccess, TFailureIn> twoTrackInput, Func<TFailureIn, TFailureOut> oneTrackFunction)
    {
        return twoTrackInput switch
        {
            TSuccess success => success,
            TFailureIn failure => oneTrackFunction(failure),
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput), twoTrackInput, null)
        };
    }

    /// <summary>Composes a result-producing function with a transformation of its failure value.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The original failure type.</typeparam>
    /// <typeparam name="TFailureOut">The transformed failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The result-producing function.</param>
    /// <param name="oneTrackFunction">The transformation invoked on failure.</param>
    /// <returns>A function that transforms failures and passes successes through.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; "invalid";
    /// var pipeline = first.MapFailure(error =&gt; error.Length);
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailureOut>> MapFailure<TInput, TSuccess, TFailureIn, TFailureOut>(this Func<TInput, Result<TSuccess, TFailureIn>> twoTrackInputFunction,
        Func<TFailureIn, TFailureOut> oneTrackFunction)
    {
        return input => twoTrackInputFunction(input).MapFailure(oneTrackFunction);
    }

    /// <summary>Composes two asynchronous result-producing functions, transforming the success value with an asynchronous function.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called. Its success value is passed to
    /// <paramref name="oneTrackFunction"/>; a failure is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccessIn">The original success type.</typeparam>
    /// <typeparam name="TSuccessOut">The transformed success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The asynchronous result-producing function.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on success.</param>
    /// <returns>A function that transforms successes and passes failures through.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x);
    /// var pipeline = first.MapAsync(x =&gt; Task.FromResult(x * 2));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccessOut, TFailure>>> MapAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
        this Func<TInput, Task<Result<TSuccessIn, TFailure>>> left, Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)
    {
        return input => left.Invoke(input).MapAsync(oneTrackFunction);
    }

    /// <summary>Asynchronously transforms the success value of a task containing a result.</summary>
    /// <remarks>After the input task completes, its success value is passed to <paramref name="oneTrackFunction"/>.
    /// A failure is propagated without invoking it. Task faults and cancellation propagate to the returned task.</remarks>
    /// <typeparam name="TSuccessIn">The input success type.</typeparam>
    /// <typeparam name="TSuccessOut">The transformed success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The task containing the input result.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on success.</param>
    /// <returns>A task containing the transformed success or the propagated failure.</returns>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;(5);
    /// var result = await input.MapAsync(x =&gt; Task.FromResult(x * 2));
    /// </code></example>
    public static async Task<Result<TSuccessOut, TFailure>> MapAsync<TSuccessIn, TSuccessOut, TFailure>(
        this Task<Result<TSuccessIn, TFailure>> twoTrackInput, Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        return result switch
        {
            TSuccessIn success => await oneTrackFunction(success).ConfigureAwait(false),
            TFailure failure => failure,
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput))
        };
    }

    /// <summary>Composes a synchronous result-producing function with an asynchronous success transformation.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called. Its success value
    /// is passed to <paramref name="oneTrackFunction"/>; a failure is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccessIn">The original success type.</typeparam>
    /// <typeparam name="TSuccessOut">The transformed success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The synchronous result-producing function.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on success.</param>
    /// <returns>A function that transforms successes and passes failures through.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.MapAsync(x =&gt; Task.FromResult(x * 2));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccessOut, TFailure>>> MapAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
        this Func<TInput, Result<TSuccessIn, TFailure>> left, Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)
    {
        return input => left.Invoke(input).MapAsync(oneTrackFunction);
    }

    /// <summary>Asynchronously transforms the success value of a result.</summary>
    /// <remarks>The success value is passed to <paramref name="oneTrackFunction"/>; a failure is propagated
    /// without invoking it. Faults and cancellation from the function's task propagate to the returned task.</remarks>
    /// <typeparam name="TSuccessIn">The input success type.</typeparam>
    /// <typeparam name="TSuccessOut">The transformed success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to transform.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on success.</param>
    /// <returns>A task containing the transformed success or the propagated failure.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; result = 5;
    /// var mapped = await result.MapAsync(x =&gt; Task.FromResult(x * 2));
    /// </code></example>
    public static Task<Result<TSuccessOut, TFailure>> MapAsync<TSuccessIn, TSuccessOut, TFailure>(
        this Result<TSuccessIn, TFailure> twoTrackInput, Func<TSuccessIn, Task<TSuccessOut>> oneTrackFunction)
    {
        return twoTrackInput.ToAsync().MapAsync(oneTrackFunction);
    }

    /// <summary>Composes two asynchronous result-producing functions, transforming the failure value with an asynchronous function.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called. Its failure value is passed to
    /// <paramref name="oneTrackFunction"/>; a success is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The original failure type.</typeparam>
    /// <typeparam name="TFailureOut">The transformed failure type.</typeparam>
    /// <param name="left">The asynchronous result-producing function.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on failure.</param>
    /// <returns>A function that transforms failures and passes successes through.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = _ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;("invalid");
    /// var pipeline = first.MapFailureAsync(error =&gt; Task.FromResult(error.Length));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailureOut>>> MapFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
        this Func<TInput, Task<Result<TSuccess, TFailureIn>>> left, Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)
    {
        return input => left.Invoke(input).MapFailureAsync(oneTrackFunction);
    }

    /// <summary>Asynchronously transforms the failure value of a task containing a result.</summary>
    /// <remarks>After the input task completes, its failure value is passed to <paramref name="oneTrackFunction"/>.
    /// A success is propagated without invoking it. Task faults and cancellation propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The input failure type.</typeparam>
    /// <typeparam name="TFailureOut">The transformed failure type.</typeparam>
    /// <param name="twoTrackInput">The task containing the input result.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on failure.</param>
    /// <returns>A task containing the original success or the transformed failure.</returns>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;("invalid");
    /// var result = await input.MapFailureAsync(error =&gt; Task.FromResult(error.Length));
    /// </code></example>
    public static async Task<Result<TSuccess, TFailureOut>> MapFailureAsync<TSuccess, TFailureIn, TFailureOut>(
        this Task<Result<TSuccess, TFailureIn>> twoTrackInput, Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        return result switch
        {
            TSuccess success => success,
            TFailureIn failure => await oneTrackFunction(failure).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput))
        };
    }

    /// <summary>Composes a synchronous result-producing function with an asynchronous failure transformation.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called. Its failure value
    /// is passed to <paramref name="oneTrackFunction"/>; a success is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The original failure type.</typeparam>
    /// <typeparam name="TFailureOut">The transformed failure type.</typeparam>
    /// <param name="left">The synchronous result-producing function.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on failure.</param>
    /// <returns>A function that transforms failures and passes successes through.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = _ =&gt; "invalid";
    /// var pipeline = first.MapFailureAsync(error =&gt; Task.FromResult(error.Length));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailureOut>>> MapFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
        this Func<TInput, Result<TSuccess, TFailureIn>> left, Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)
    {
        return input => left.Invoke(input).MapFailureAsync(oneTrackFunction);
    }

    /// <summary>Asynchronously transforms the failure value of a result.</summary>
    /// <remarks>The failure value is passed to <paramref name="oneTrackFunction"/>; a success is propagated
    /// without invoking it. Faults and cancellation from the function's task propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The input failure type.</typeparam>
    /// <typeparam name="TFailureOut">The transformed failure type.</typeparam>
    /// <param name="twoTrackInput">The result to transform.</param>
    /// <param name="oneTrackFunction">The asynchronous transformation invoked on failure.</param>
    /// <returns>A task containing the original success or the transformed failure.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; result = "invalid";
    /// var mapped = await result.MapFailureAsync(error =&gt; Task.FromResult(error.Length));
    /// </code></example>
    public static Task<Result<TSuccess, TFailureOut>> MapFailureAsync<TSuccess, TFailureIn, TFailureOut>(
        this Result<TSuccess, TFailureIn> twoTrackInput, Func<TFailureIn, Task<TFailureOut>> oneTrackFunction)
    {
        return twoTrackInput.ToAsync().MapFailureAsync(oneTrackFunction);
    }
}