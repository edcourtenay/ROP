using System;
using System.Threading;
using System.Threading.Tasks;

namespace EdCourtenay.ROP.Tests;

public class ExceptionPropagationTests
{
    [Fact]
    public void Bind_should_propagate_exceptions_thrown_by_the_function()
    {
        Result<int, string> result = 5;

        Action bind = () => result.Bind<int, int, string>(_ => throw new InvalidOperationException("boom"));

        bind.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void BindFailure_should_propagate_exceptions_thrown_by_the_function()
    {
        Result<int, string> result = "failure";

        Action bindFailure = () => result.BindFailure<int, string, string>(_ => throw new InvalidOperationException("boom"));

        bindFailure.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void Map_should_propagate_exceptions_thrown_by_the_function()
    {
        Result<int, string> result = 5;

        Action map = () => result.Map<int, int, string>(_ => throw new InvalidOperationException("boom"));

        map.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void Tee_should_propagate_exceptions_thrown_by_the_action()
    {
        Result<int, string> result = 5;

        Action tee = () => result.Tee(_ => throw new InvalidOperationException("boom"));

        tee.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void Handle_should_propagate_exceptions_thrown_by_the_action()
    {
        Result<int, string> result = 5;

        Action handle = () => result.Handle(_ => throw new InvalidOperationException("boom"), _ => { });

        handle.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void Merge_should_propagate_exceptions_thrown_by_the_function()
    {
        Result<int, string> result = 5;

        Action merge = () => result.Merge(_ => throw new InvalidOperationException("boom"), _ => 0);

        merge.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public void ToAsync_should_throw_synchronously_when_the_function_throws()
    {
        Func<int, Result<int, string>> pipeline = _ => throw new InvalidOperationException("boom");

        Action toAsync = () => pipeline.ToAsync()(5);

        toAsync.Should().ThrowExactly<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public async Task BindAsync_should_propagate_faults_from_the_function()
    {
        Result<int, string> result = 5;

        Func<Task> bindAsync = () => result.BindAsync(_ => Task.FromException<Result<int, string>>(new InvalidOperationException("boom")));

        await bindAsync.Should().ThrowExactlyAsync<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public async Task MapAsync_should_propagate_faults_from_the_function()
    {
        Result<int, string> result = 5;

        Func<Task> mapAsync = () => result.MapAsync(_ => Task.FromException<string>(new InvalidOperationException("boom")));

        await mapAsync.Should().ThrowExactlyAsync<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public async Task HandleAsync_should_propagate_faults_from_the_action()
    {
        Result<int, string> result = 5;

        Func<Task> handleAsync = () => result.HandleAsync(_ => Task.FromException(new InvalidOperationException("boom")), _ => Task.CompletedTask);

        await handleAsync.Should().ThrowExactlyAsync<InvalidOperationException>().WithMessage("boom");
    }

    [Fact]
    public async Task BindAsync_should_propagate_task_cancellation()
    {
        Result<int, string> result = 5;
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Func<Task> bindAsync = () => result.BindAsync(_ => Task.FromCanceled<Result<int, string>>(cancellation.Token));

        await bindAsync.Should().ThrowExactlyAsync<TaskCanceledException>();
    }
}