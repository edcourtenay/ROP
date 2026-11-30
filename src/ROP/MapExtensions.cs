using System;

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
}
