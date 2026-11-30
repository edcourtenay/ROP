using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP;

/// <summary>Adapts results and result-producing functions to tasks.</summary>
/// <remarks>Adapted functions run synchronously when the returned function is called; exceptions they throw are thrown synchronously.</remarks>
public static class ToAsyncExtensions
{
    /// <summary>Adapts a synchronous result-producing function to return a task.</summary>
    /// <remarks>The original function runs synchronously when the returned function is called; its result is wrapped
    /// in an already completed task. Exceptions thrown by the original function are thrown synchronously.</remarks>
    /// <typeparam name="TInput">The function's input type.</typeparam>
    /// <typeparam name="TSuccess">The result's success type.</typeparam>
    /// <typeparam name="TFailure">The result's failure type.</typeparam>
    /// <param name="twoTrackFunction">The synchronous function to adapt.</param>
    /// <returns>A function that wraps each result in a completed task.</returns>
    /// <example><code>
    /// Func&lt;int, Result&lt;int, string&gt;&gt; compute = x =&gt; x + 1;
    /// var result = await compute.ToAsync()(1);
    /// </code></example>
    public static Func<TInput, Task<Result<TSuccess, TFailure>>> ToAsync<TInput, TSuccess, TFailure>(this Func<TInput, Result<TSuccess, TFailure>> twoTrackFunction)
    {
        return input => twoTrackFunction.Invoke(input).ToAsync();
    }

    /// <summary>Wraps a result in an already completed task.</summary>
    /// <typeparam name="TSuccess">The result's success type.</typeparam>
    /// <typeparam name="TFailure">The result's failure type.</typeparam>
    /// <param name="twoTrackInput">The result to wrap, whether successful or failed.</param>
    /// <returns>A completed task containing the original result.</returns>
    /// <example><code>
    /// Result&lt;int, string&gt; input = 1;
    /// var result = await input.ToAsync();
    /// </code></example>
    public static Task<Result<TSuccess, TFailure>> ToAsync<TSuccess, TFailure>(this Result<TSuccess, TFailure> twoTrackInput)
    {
        return Task.FromResult(twoTrackInput);
    }
}
