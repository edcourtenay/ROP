using System;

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
}
