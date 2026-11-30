using System;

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
    /// <param name="result">The result-producing function.</param>
    /// <param name="teeAction">The action invoked on success.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.Tee(x =&gt; Console.WriteLine(x));
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> Tee<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> result,
        Action<TSuccess> teeAction)
    {
        return input => result(input).Tee(teeAction);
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
    /// <param name="result">The result-producing function.</param>
    /// <param name="teeAction">The action invoked on failure.</param>
    /// <returns>A function that performs the action and returns the original result.</returns>
    /// <example><code>Func&lt;int, Result&lt;int, string&gt;&gt; first = x =&gt; x;
    /// var pipeline = first.TeeFailure(error =&gt; Console.WriteLine(error));
    /// var result = pipeline(5);</code></example>
    public static Func<TInput, Result<TSuccess, TFailure>> TeeFailure<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> result,
        Action<TFailure> teeAction)
    {
        return input => result(input).TeeFailure(teeAction);
    }
}
