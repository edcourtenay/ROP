using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Invokes an action for the track a result is on.</summary>
/// <remarks>Exceptions thrown by supplied actions propagate to the caller; they are not converted to failure results.</remarks>
public static class HandleExtensions
{
    /// <summary>Invokes the action for the result's track; a failure is ignored if no failure action is supplied.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to handle.</param>
    /// <param name="onSuccess">The action invoked on success.</param>
    /// <param name="onFailure">The optional action invoked on failure.</param>
    /// <example><code>Result&lt;int, string&gt; result = 5;
    /// result.Handle(x =&gt; Console.WriteLine(x), error =&gt; Console.WriteLine(error));</code></example>
    public static void Handle<TSuccess, TFailure>(this Result<TSuccess, TFailure> twoTrackInput, Action<TSuccess> onSuccess, Action<TFailure>? onFailure = null)
    {
        switch (twoTrackInput)
        {
            case TSuccess success:
                onSuccess(success);
                break;
            case TFailure failure:
                onFailure?.Invoke(failure);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(twoTrackInput), twoTrackInput, null);
        }
    }

    /// <summary>Creates an action that handles the result of a function using the appropriate track action.</summary>
    /// <typeparam name="TInput">The input type of the returned action.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInputFunction">The result-producing function.</param>
    /// <param name="onSuccess">The action invoked on success.</param>
    /// <param name="onFailure">The optional action invoked on failure; if omitted, failures are ignored.</param>
    /// <returns>An action that evaluates and handles the result.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var handle = first.Handle(x =&gt; Console.WriteLine(x));
    /// handle(5);</code></example>
    public static Action<TInput> Handle<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> twoTrackInputFunction, Action<TSuccess> onSuccess, Action<TFailure>? onFailure = null)
    {
        return input => twoTrackInputFunction(input).Handle(onSuccess, onFailure);
    }

    /// <summary>Creates an asynchronous action that handles the result of a function using the appropriate track action.</summary>
    /// <typeparam name="TInput">The input type of the returned action.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The asynchronous result-producing function.</param>
    /// <param name="onSuccess">The asynchronous action invoked on success.</param>
    /// <param name="onFailure">The optional asynchronous action invoked on failure; if omitted, failures are ignored.</param>
    /// <returns>An asynchronous action that evaluates and handles the result.</returns>
    /// <example><code>
    /// Func&lt;int, Task&lt;Result&lt;int, string&gt;&gt;&gt; first = x =&gt; Task.FromResult&lt;Result&lt;int, string&gt;&gt;(x);
    /// var handle = first.HandleAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// await handle(5);
    /// </code></example>
    public static Func<TInput, Task> HandleAsync<TInput, TSuccess, TFailure>(this Func<TInput, Task<Result<TSuccess, TFailure>>> left,
        Func<TSuccess, Task> onSuccess, Func<TFailure, Task>? onFailure = null)
    {
        return input => left.Invoke(input).HandleAsync(onSuccess, onFailure);
    }

    /// <summary>Asynchronously invokes the action for the result's track; a failure is ignored if no failure action is supplied.</summary>
    /// <remarks>After the input task completes, the action for the applicable track is invoked. Task faults and
    /// cancellation propagate to the returned task.</remarks>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The task containing the result to handle.</param>
    /// <param name="onSuccess">The asynchronous action invoked on success.</param>
    /// <param name="onFailure">The optional asynchronous action invoked on failure.</param>
    /// <returns>A task that completes when the applicable action has been invoked.</returns>
    /// <example><code>
    /// Task&lt;Result&lt;int, string&gt;&gt; input = Task.FromResult&lt;Result&lt;int, string&gt;&gt;(5);
    /// await input.HandleAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// </code></example>
    public static async Task HandleAsync<TSuccess, TFailure>(this Task<Result<TSuccess, TFailure>> twoTrackInput,
        Func<TSuccess, Task> onSuccess, Func<TFailure, Task>? onFailure = null)
    {
        var result = await twoTrackInput.ConfigureAwait(false);
        switch (result)
        {
            case TSuccess success:
                await onSuccess(success).ConfigureAwait(false);
                break;
            case TFailure failure:
                if (onFailure is not null)
                {
                    await onFailure(failure).ConfigureAwait(false);
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(twoTrackInput), result, null);
        }
    }

    /// <summary>Creates an asynchronous action that handles the result of a function using the appropriate track action.</summary>
    /// <typeparam name="TInput">The input type of the returned action.</typeparam>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="left">The synchronous result-producing function.</param>
    /// <param name="onSuccess">The asynchronous action invoked on success.</param>
    /// <param name="onFailure">The optional asynchronous action invoked on failure; if omitted, failures are ignored.</param>
    /// <returns>An asynchronous action that evaluates and handles the result.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var handle = first.HandleAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// await handle(5);
    /// </code></example>
    public static Func<TInput, Task> HandleAsync<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> left,
        Func<TSuccess, Task> onSuccess, Func<TFailure, Task>? onFailure = null)
    {
        return input => left.Invoke(input).HandleAsync(onSuccess, onFailure);
    }

    /// <summary>Asynchronously invokes the action for the result's track; a failure is ignored if no failure action is supplied.</summary>
    /// <typeparam name="TSuccess">The success type.</typeparam>
    /// <typeparam name="TFailure">The failure type.</typeparam>
    /// <param name="twoTrackInput">The result to handle.</param>
    /// <param name="onSuccess">The asynchronous action invoked on success.</param>
    /// <param name="onFailure">The optional asynchronous action invoked on failure.</param>
    /// <returns>A task that completes when the applicable action has been invoked.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; result = 5;
    /// await result.HandleAsync(x =&gt; Task.Run(() =&gt; Console.WriteLine(x)));
    /// </code></example>
    public static Task HandleAsync<TSuccess, TFailure>(this Result<TSuccess, TFailure> twoTrackInput,
        Func<TSuccess, Task> onSuccess, Func<TFailure, Task>? onFailure = null)
    {
        return twoTrackInput.ToAsync().HandleAsync(onSuccess, onFailure);
    }
}