using System;

namespace EdCourtenay.ROP;

/// <summary>Applies single-track functions and wraps their output as a success.</summary>
/// <remarks>Exceptions thrown by supplied functions propagate to the caller; they are not converted to failure results.</remarks>
public static class SwitchExtensions
{
    /// <summary>Applies a single-track function to a value and wraps its output as a success.</summary>
    /// <typeparam name="TInput">The input type.</typeparam>
    /// <typeparam name="TSuccess">The function's output and result success type.</typeparam>
    /// <typeparam name="TFailure">The failure type of the result.</typeparam>
    /// <param name="input">The value supplied to the function.</param>
    /// <param name="oneTrackFunction">The function to apply.</param>
    /// <returns>A success result containing the function's output.</returns>
    /// <example><code>var result = 5.Switch&lt;int, int, string&gt;(x =&gt; x * 2);</code></example>
    public static Result<TSuccess, TFailure> Switch<TInput, TSuccess, TFailure>(this TInput input, Func<TInput, TSuccess> oneTrackFunction)
    {
        return oneTrackFunction(input);
    }

    /// <summary>Converts a single-track function into one that wraps its output as a success.</summary>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The function's output and result success type.</typeparam>
    /// <typeparam name="TFailure">The failure type of the result.</typeparam>
    /// <param name="func">The single-track function to wrap.</param>
    /// <returns>A function that returns a success result for each output.</returns>
    /// <example><code>Func&lt;int, int&gt; doubleValue = x =&gt; x * 2;
    /// var switched = doubleValue.Switch&lt;int, int, string&gt;();
    /// var result = switched(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> Switch<TInput, TSuccess, TFailure>(this Func<TInput, TSuccess> func)
    {
        return input => input.Switch<TInput, TSuccess, TFailure>(func);
    }
}
