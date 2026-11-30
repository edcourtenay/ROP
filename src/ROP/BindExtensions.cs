using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Binds results and result-producing functions to operations on the success or failure track.</summary>
/// <remarks>Exceptions thrown by supplied functions propagate to the caller and are not converted to failure results. Task faults and cancellation propagate to the returned task.</remarks>
public static class BindExtensions
{
    /// <summary>Applies a result-producing function to a success, or passes a failure through unchanged.</summary>
    /// <typeparam name="TSuccessIn">The input success type.</typeparam>
    /// <typeparam name="TSuccessOut">The output success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to bind.</param>
    /// <param name="switchFunction">The function invoked for a success.</param>
    /// <returns>The function's result on success, or the original failure.</returns>
    /// <example><code>Result&lt;int, string&gt; result = 5;
    /// var next = result.Bind(x =&gt; (Result&lt;int, string&gt;)(x * 2));</code></example>
    public static Result<TSuccessOut, TFailure> Bind<TSuccessIn, TSuccessOut, TFailure>(this Result<TSuccessIn, TFailure> twoTrackInput,
        Func<TSuccessIn, Result<TSuccessOut, TFailure>> switchFunction)
    {
        return twoTrackInput switch
        {
            TSuccessIn success => switchFunction(success),
            TFailure failure => failure,
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput), twoTrackInput, null)
        };
    }

    /// <summary>Composes a result-producing function with another operation that runs only on success.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccessIn">The first function's success type.</typeparam>
    /// <typeparam name="TSuccessOut">The second function's success type.</typeparam>
    /// <typeparam name="TFailure">The shared failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The first result-producing function.</param>
    /// <param name="switchFunction">The operation invoked on success.</param>
    /// <returns>A function that runs the operations in sequence, passing failures through.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.Bind(x =&gt; (Result&lt;int, string&gt;)(x * 2));
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccessOut, TFailure>> Bind<TInput, TSuccessIn, TSuccessOut, TFailure>(this Func<TInput, Result<TSuccessIn, TFailure>> twoTrackInputFunction,
        Func<TSuccessIn, Result<TSuccessOut, TFailure>> switchFunction)
    {
        return input => twoTrackInputFunction(input).Bind(switchFunction);
    }

    /// <summary>Applies a result-producing function to a failure, or passes a success through unchanged.</summary>
    /// <remarks>Because the function returns a result, a failure can be recovered to a success.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The input failure type.</typeparam>
    /// <typeparam name="TFailureOut">The output failure type.</typeparam>
    /// <param name="twoTrackInput">The result to bind.</param>
    /// <param name="switchFunction">The function invoked for a failure.</param>
    /// <returns>The function's result on failure, or the original success.</returns>
    /// <example><code>Result&lt;int, string&gt; result = "invalid";
    /// var recovered = result.BindFailure(error =&gt; (Result&lt;int, string&gt;)(-1));</code></example>
    public static Result<TSuccess, TFailureOut> BindFailure<TSuccess, TFailureIn, TFailureOut>(this Result<TSuccess, TFailureIn> twoTrackInput,
        Func<TFailureIn, Result<TSuccess, TFailureOut>> switchFunction)
    {
        return twoTrackInput switch
        {
            TSuccess success => success,
            TFailureIn failure => switchFunction(failure),
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput), twoTrackInput, null)
        };
    }

    /// <summary>Composes a result-producing function with another operation that runs only on failure.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The first function's failure type.</typeparam>
    /// <typeparam name="TFailureOut">The second function's failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The first result-producing function.</param>
    /// <param name="switchFunction">The operation invoked on failure.</param>
    /// <returns>A function that runs the operations in sequence, passing successes through.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; "invalid";
    /// var pipeline = first.BindFailure(error =&gt; (Result&lt;int, string&gt;)(-1));
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailureOut>> BindFailure<TInput, TSuccess, TFailureIn, TFailureOut>(this Func<TInput, Result<TSuccess, TFailureIn>> twoTrackInputFunction,
        Func<TFailureIn, Result<TSuccess, TFailureOut>> switchFunction)
    {
        return input => twoTrackInputFunction(input).BindFailure(switchFunction);
    }

    /// <summary>Composes two asynchronous result-producing functions.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called. Its successful value is passed to
    /// <paramref name="right"/>; a failure is propagated without invoking <paramref name="right"/>.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccessIn">The success type produced by the first function.</typeparam>
    /// <typeparam name="TSuccessOut">The success type produced by the second function.</typeparam>
    /// <typeparam name="TFailure">The failure type shared by both functions.</typeparam>
    /// <param name="left">The asynchronous first function.</param>
    /// <param name="right">The asynchronous function to invoke on success.</param>
    /// <returns>A function that produces the composed asynchronous result.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x);
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; next = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x + 1);
    /// var result = await first.BindAsync(next)(1);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccessOut, TFailure>>> BindAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(
        this Func<TInput, Task<Result<TSuccessIn, TFailure>>> left, Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> right)
    {
        return input => left.Invoke(input).BindAsync(right);
    }

    /// <summary>Asynchronously binds a task containing a result to another result-producing function.</summary>
    /// <remarks>After the input task completes, its success value is passed to <paramref name="switchFunction"/>.
    /// A failure is propagated without invoking the function. Task faults and cancellation propagate to the returned task.</remarks>
    /// <typeparam name="TSuccessIn">The input result's success type.</typeparam>
    /// <typeparam name="TSuccessOut">The function's success type.</typeparam>
    /// <typeparam name="TFailure">The failure type shared by both results.</typeparam>
    /// <param name="twoTrackInput">The task containing the input result.</param>
    /// <param name="switchFunction">The asynchronous function to invoke on success.</param>
    /// <returns>A task containing the function's result or the propagated failure.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The completed result matches neither the success nor failure type.</exception>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;(1);
    /// var result = await input.BindAsync(x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x + 1));
    /// </code></example>
    public static Task<Result<TSuccessOut, TFailure>> BindAsync<TSuccessIn, TSuccessOut, TFailure>(this Task<Result<TSuccessIn, TFailure>> twoTrackInput,
        Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> switchFunction)
    {
        return twoTrackInput.WhenSuccessful(switchFunction);
    }

    /// <summary>Composes a synchronous result-producing function with an asynchronous one.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called. Its successful value
    /// is passed to <paramref name="right"/>; a failure is propagated without invoking <paramref name="right"/>.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccessIn">The success type produced by the first function.</typeparam>
    /// <typeparam name="TSuccessOut">The success type produced by the second function.</typeparam>
    /// <typeparam name="TFailure">The failure type shared by both functions.</typeparam>
    /// <param name="left">The synchronous first function.</param>
    /// <param name="right">The asynchronous function to invoke on success.</param>
    /// <returns>A function that produces the composed asynchronous result.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; next = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x + 1);
    /// var result = await first.BindAsync(next)(1);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccessOut, TFailure>>> BindAsync<TInput, TSuccessIn, TSuccessOut, TFailure>(this Func<TInput, Result<TSuccessIn, TFailure>> left,
        Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> right)
    {
        return input => left.Invoke(input).BindAsync(right);
    }

    /// <summary>Asynchronously binds a result to another result-producing function.</summary>
    /// <remarks>The success value is passed to <paramref name="asyncSwitchFunction"/>; a failure is propagated
    /// without invoking it. Faults and cancellation from the function's task propagate to the returned task.</remarks>
    /// <typeparam name="TSuccessIn">The input result's success type.</typeparam>
    /// <typeparam name="TSuccessOut">The function's success type.</typeparam>
    /// <typeparam name="TFailure">The failure type shared by both results.</typeparam>
    /// <param name="twoTrackInput">The input result.</param>
    /// <param name="asyncSwitchFunction">The asynchronous function to invoke on success.</param>
    /// <returns>A task containing the function's result or the propagated failure.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The input result matches neither the success nor failure type.</exception>
    /// <example><code>
    /// Result&lt;int, string&gt; input = 1;
    /// var result = await input.BindAsync(x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x + 1));
    /// </code></example>
    public static Task<Result<TSuccessOut, TFailure>> BindAsync<TSuccessIn, TSuccessOut, TFailure>(this Result<TSuccessIn, TFailure> twoTrackInput,
        Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> asyncSwitchFunction)
    {
        return twoTrackInput.ToAsync().BindAsync(asyncSwitchFunction);
    }

    /// <summary>Composes two asynchronous result-producing functions on the failure track.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called. Its failure value is passed to
    /// <paramref name="right"/>; a success is propagated without invoking <paramref name="right"/>.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type produced by the first function.</typeparam>
    /// <typeparam name="TFailureIn">The failure type produced by the first function.</typeparam>
    /// <typeparam name="TFailureOut">The failure type produced by the second function.</typeparam>
    /// <param name="left">The asynchronous first function.</param>
    /// <param name="right">The asynchronous function to invoke on failure.</param>
    /// <returns>A function that produces the composed asynchronous result.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = _ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;("invalid");
    /// Func&lt;string, Task&lt;Result&lt;int, string&gt;&gt;&gt; recover = _ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(-1);
    /// var result = await first.BindFailureAsync(recover)(1);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailureOut>>> BindFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
        this Func<TInput, Task<Result<TSuccess, TFailureIn>>> left, Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> right)
    {
        return input => left.Invoke(input).BindFailureAsync(right);
    }

    /// <summary>Asynchronously binds a task containing a result to another result-producing function on the failure track.</summary>
    /// <remarks>After the input task completes, its failure value is passed to <paramref name="switchFunction"/>.
    /// A success is propagated without invoking the function. Task faults and cancellation propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The input failure type.</typeparam>
    /// <typeparam name="TFailureOut">The function's failure type.</typeparam>
    /// <param name="twoTrackInput">The task containing the input result.</param>
    /// <param name="switchFunction">The asynchronous function to invoke on failure.</param>
    /// <returns>A task containing the function's result or the propagated success.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The completed result matches neither the success nor failure type.</exception>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;("invalid");
    /// var result = await input.BindFailureAsync(_ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(-1));
    /// </code></example>
    public static Task<Result<TSuccess, TFailureOut>> BindFailureAsync<TSuccess, TFailureIn, TFailureOut>(
        this Task<Result<TSuccess, TFailureIn>> twoTrackInput, Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> switchFunction)
    {
        return twoTrackInput.WhenFailed(switchFunction);
    }

    /// <summary>Composes a synchronous result-producing function with an asynchronous operation on the failure track.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called. Its failure value
    /// is passed to <paramref name="right"/>; a success is propagated without invoking <paramref name="right"/>.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type produced by the first function.</typeparam>
    /// <typeparam name="TFailureIn">The failure type produced by the first function.</typeparam>
    /// <typeparam name="TFailureOut">The failure type produced by the second function.</typeparam>
    /// <param name="left">The synchronous first function.</param>
    /// <param name="right">The asynchronous function to invoke on failure.</param>
    /// <returns>A function that produces the composed asynchronous result.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = _ =&gt; "invalid";
    /// Func&lt;string, Task&lt;Result&lt;int, string&gt;&gt;&gt; recover = _ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(-1);
    /// var result = await first.BindFailureAsync(recover)(1);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailureOut>>> BindFailureAsync<TInput, TSuccess, TFailureIn, TFailureOut>(
        this Func<TInput, Result<TSuccess, TFailureIn>> left, Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> right)
    {
        return input => left.Invoke(input).BindFailureAsync(right);
    }

    /// <summary>Asynchronously binds a result to another result-producing function on the failure track.</summary>
    /// <remarks>The failure value is passed to <paramref name="asyncSwitchFunction"/>; a success is propagated
    /// without invoking it. Faults and cancellation from the function's task propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailureIn">The input failure type.</typeparam>
    /// <typeparam name="TFailureOut">The function's failure type.</typeparam>
    /// <param name="twoTrackInput">The input result.</param>
    /// <param name="asyncSwitchFunction">The asynchronous function to invoke on failure.</param>
    /// <returns>A task containing the function's result or the propagated success.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The input result matches neither the success nor failure type.</exception>
    /// <example><code>
    /// Result&lt;int, string&gt; input = "invalid";
    /// var result = await input.BindFailureAsync(_ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(-1));
    /// </code></example>
    public static Task<Result<TSuccess, TFailureOut>> BindFailureAsync<TSuccess, TFailureIn, TFailureOut>(
        this Result<TSuccess, TFailureIn> twoTrackInput, Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> asyncSwitchFunction)
    {
        return twoTrackInput.ToAsync().BindFailureAsync(asyncSwitchFunction);
    }

    private static async Task<Result<TSuccessOut, TFailure>> WhenSuccessful<TSuccessIn, TSuccessOut, TFailure>(this Task<Result<TSuccessIn, TFailure>> twoTrackInput,
        Func<TSuccessIn, Task<Result<TSuccessOut, TFailure>>> func)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        return result switch
        {
            TSuccessIn success => await func(success).ConfigureAwait(false),
            TFailure failure => failure,
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput))
        };
    }

    private static async Task<Result<TSuccess, TFailureOut>> WhenFailed<TSuccess, TFailureIn, TFailureOut>(this Task<Result<TSuccess, TFailureIn>> twoTrackInput,
        Func<TFailureIn, Task<Result<TSuccess, TFailureOut>>> func)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        return result switch
        {
            TSuccess success => success,
            TFailureIn failure => await func(failure).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(twoTrackInput))
        };
    }
}