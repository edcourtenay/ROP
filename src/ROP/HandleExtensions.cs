using System;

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
}
