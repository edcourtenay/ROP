using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Performs actions on a result's track and returns the original result.</summary>
/// <remarks>Exceptions thrown by supplied actions propagate to the caller; they are not converted to failure results.</remarks>
public static class TeeExtensions
{
    /// <summary>Performs an action on a success and returns the original result.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="input">The result to inspect.</param>
    /// <param name="teeAction">The action invoked on success.</param>
    /// <returns>The original result, unchanged.</returns>
    /// <example><code>Result&lt;int, string&gt; result = 5;
    /// var unchanged = result.Tee(x =&gt; Console.WriteLine(x));</code></example>
    public static Result<TSuccess, TFailure> Tee<TSuccess, TFailure>(this Result<TSuccess, TFailure> input, Action<TSuccess> teeAction)
    {
        switch (input)
        {
            case TSuccess success:
                teeAction(success);
                break;
            case TFailure:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(input), input, null);
        }

        return input;
    }

    /// <summary>Composes a result-producing function with a success-side action.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The result-producing function.</param>
    /// <param name="teeAction">The action invoked on success.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.Tee(x =&gt; Console.WriteLine(x));
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> Tee<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
        Action<TSuccess> teeAction)
    {
        return input => twoTrackInputFunction(input).Tee(teeAction);
    }

    /// <summary>Performs an action on a failure and returns the original result.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="input">The result to inspect.</param>
    /// <param name="teeAction">The action invoked on failure.</param>
    /// <returns>The original result, unchanged.</returns>
    /// <example><code>Result&lt;int, string&gt; result = "invalid";
    /// var unchanged = result.TeeFailure(error =&gt; Console.WriteLine(error));</code></example>
    public static Result<TSuccess, TFailure> TeeFailure<TSuccess, TFailure>(this Result<TSuccess, TFailure> input, Action<TFailure> teeAction)
    {
        switch (input)
        {
            case TSuccess:
                break;
            case TFailure failure:
                teeAction(failure);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(input), input, null);
        }

        return input;
    }

    /// <summary>Composes a result-producing function with a failure-side action.</summary>
    /// <typeparam name="TInput">The input type of the composed function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The result-producing function.</param>
    /// <param name="teeAction">The action invoked on failure.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.TeeFailure(error =&gt; Console.WriteLine(error));
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> TeeFailure<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction,
        Action<TFailure> teeAction)
    {
        return input => twoTrackInputFunction(input).TeeFailure(teeAction);
    }

    /// <summary>Composes an asynchronous result-producing function with an asynchronous success-side action.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called. Its success value is passed to
    /// <paramref name="teeAction"/>; a failure is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The asynchronous result-producing function.</param>
    /// <param name="teeAction">The asynchronous action invoked on success.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x);
    /// var pipeline = first.TeeAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> TeeAsync<TInput, TSuccess, TFailure>(
        this Func<TInput, Task<Result<TSuccess, TFailure>>> left, Func<TSuccess, Task> teeAction)
    {
        return input => left.Invoke(input).TeeAsync(teeAction);
    }

    /// <summary>Asynchronously performs an action on a success and returns the original result.</summary>
    /// <remarks>After the input task completes, the action runs only for a success. Task faults and cancellation
    /// propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The task containing the result to inspect.</param>
    /// <param name="teeAction">The asynchronous action invoked on success.</param>
    /// <returns>A task containing the original result, unchanged.</returns>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;(5);
    /// var result = await input.TeeAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// </code></example>
    public static async Task<Result<TSuccess, TFailure>> TeeAsync<TSuccess, TFailure>(
        this Task<Result<TSuccess, TFailure>> twoTrackInput, Func<TSuccess, Task> teeAction)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        switch (result)
        {
            case TSuccess success:
                await teeAction(success).ConfigureAwait(false);
                break;
            case TFailure:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(twoTrackInput), result, null);
        }

        return result;
    }

    /// <summary>Composes a synchronous result-producing function with an asynchronous success-side action.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called. Its success value
    /// is passed to <paramref name="teeAction"/>; a failure is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The synchronous result-producing function.</param>
    /// <param name="teeAction">The asynchronous action invoked on success.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.TeeAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> TeeAsync<TInput, TSuccess, TFailure>(
        this Func<TInput, Result<TSuccess, TFailure>> left, Func<TSuccess, Task> teeAction)
    {
        return input => left.Invoke(input).TeeAsync(teeAction);
    }

    /// <summary>Asynchronously performs an action on a success and returns the original result.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to inspect.</param>
    /// <param name="teeAction">The asynchronous action invoked on success.</param>
    /// <returns>A task containing the original result, unchanged.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; result = 5;
    /// var unchanged = await result.TeeAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// </code></example>
    public static Task<Result<TSuccess, TFailure>> TeeAsync<TSuccess, TFailure>(
        this Result<TSuccess, TFailure> twoTrackInput, Func<TSuccess, Task> teeAction)
    {
        return twoTrackInput.ToAsync().TeeAsync(teeAction);
    }

    /// <summary>Composes an asynchronous result-producing function with an asynchronous failure-side action.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> when called. Its failure value is passed to
    /// <paramref name="teeAction"/>; a success is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The asynchronous result-producing function.</param>
    /// <param name="teeAction">The asynchronous action invoked on failure.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = _ =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;("invalid");
    /// var pipeline = first.TeeFailureAsync(error =&gt; Task.Run(() =&gt; Console.WriteLine(error)));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> TeeFailureAsync<TInput, TSuccess, TFailure>(
        this Func<TInput, Task<Result<TSuccess, TFailure>>> left, Func<TFailure, Task> teeAction)
    {
        return input => left.Invoke(input).TeeFailureAsync(teeAction);
    }

    /// <summary>Asynchronously performs an action on a failure and returns the original result.</summary>
    /// <remarks>After the input task completes, the action runs only for a failure. Task faults and cancellation
    /// propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The task containing the result to inspect.</param>
    /// <param name="teeAction">The asynchronous action invoked on failure.</param>
    /// <returns>A task containing the original result, unchanged.</returns>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;("invalid");
    /// var result = await input.TeeFailureAsync(error =&gt; Task.Run(() =&gt; Console.WriteLine(error)));
    /// </code></example>
    public static async Task<Result<TSuccess, TFailure>> TeeFailureAsync<TSuccess, TFailure>(
        this Task<Result<TSuccess, TFailure>> twoTrackInput, Func<TFailure, Task> teeAction)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        switch (result)
        {
            case TSuccess:
                break;
            case TFailure failure:
                await teeAction(failure).ConfigureAwait(false);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(twoTrackInput), result, null);
        }

        return result;
    }

    /// <summary>Composes a synchronous result-producing function with an asynchronous failure-side action.</summary>
    /// <remarks>The returned function invokes <paramref name="left"/> synchronously when called. Its failure value
    /// is passed to <paramref name="teeAction"/>; a success is propagated without invoking it.</remarks>
    /// <typeparam name="TInput">The input type of the first function.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The synchronous result-producing function.</param>
    /// <param name="teeAction">The asynchronous action invoked on failure.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = _ =&gt; "invalid";
    /// var pipeline = first.TeeFailureAsync(error =&gt; Task.Run(() =&gt; Console.WriteLine(error)));
    /// var result = await pipeline(5);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> TeeFailureAsync<TInput, TSuccess, TFailure>(
        this Func<TInput, Result<TSuccess, TFailure>> left, Func<TFailure, Task> teeAction)
    {
        return input => left.Invoke(input).TeeFailureAsync(teeAction);
    }

    /// <summary>Asynchronously performs an action on a failure and returns the original result.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to inspect.</param>
    /// <param name="teeAction">The asynchronous action invoked on failure.</param>
    /// <returns>A task containing the original result, unchanged.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; result = "invalid";
    /// var unchanged = await result.TeeFailureAsync(error =&gt; Task.Run(() =&gt; Console.WriteLine(error)));
    /// </code></example>
    public static Task<Result<TSuccess, TFailure>> TeeFailureAsync<TSuccess, TFailure>(
        this Result<TSuccess, TFailure> twoTrackInput, Func<TFailure, Task> teeAction)
    {
        return twoTrackInput.ToAsync().TeeFailureAsync(teeAction);
    }
}