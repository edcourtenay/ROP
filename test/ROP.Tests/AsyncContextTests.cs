using System;
using System.Threading;
using System.Threading.Tasks;

namespace EdCourtenay.ROP.Tests;

public class AsyncContextTests
{
    [Fact]
    public async Task Asynchronous_bind_should_not_capture_the_synchronization_context()
    {
        var original = SynchronizationContext.Current;
        var context = new CountingSynchronizationContext();

        Result<int, string> result = 1;
        Task<Result<int, string>> task;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            task = result.BindAsync(x => Task.Delay(50).ContinueWith(_ => (Result<int, string>)(x + 1)));
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(original);
        }

        var bound = await task;

        bound.IsValid.Should().BeTrue();
        context.PostCount.Should().Be(0);
    }

    [Fact]
    public async Task Asynchronous_handle_should_not_capture_the_synchronization_context()
    {
        var original = SynchronizationContext.Current;
        var context = new CountingSynchronizationContext();

        Result<int, string> result = 1;
        Task task;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            task = result.HandleAsync(_ => Task.Delay(50), _ => Task.Delay(50));
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(original);
        }

        await task;

        context.PostCount.Should().Be(0);
    }

    // Records posts and runs them on the thread pool so a captured continuation cannot deadlock the test.
    private sealed class CountingSynchronizationContext : SynchronizationContext
    {
        private int _postCount;

        public int PostCount => Volatile.Read(ref _postCount);

        public override void Post(SendOrPostCallback d, object? state)
        {
            Interlocked.Increment(ref _postCount);
            ThreadPool.QueueUserWorkItem(_ => d(state));
        }
    }
}