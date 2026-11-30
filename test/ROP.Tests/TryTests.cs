using System;
using System.Threading;
using System.Threading.Tasks;

namespace EdCourtenay.ROP.Tests;

public class TryTests
{
    [Fact]
    public void Try_should_return_success_when_the_function_succeeds()
    {
        var result = Result.Try(() => 5, error => error.Message);

        result.Handle(
            success => success.Should().Be(5),
            _ => throw new Exception("Expected success"));
    }

    [Fact]
    public void Try_should_convert_a_thrown_exception_to_failure()
    {
        var result = Result.Try<int, string>(() => throw new InvalidOperationException("boom"), error => error.Message);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("boom"));
    }

    [Fact]
    public void Try_should_propagate_exceptions_thrown_by_the_converter()
    {
        Action tryCall = () => Result.Try<int, string>(() => throw new InvalidOperationException("boom"), _ => throw new FormatException("converter"));

        tryCall.Should().ThrowExactly<FormatException>().WithMessage("converter");
    }

    [Fact]
    public void Try_should_propagate_operation_cancelled_exceptions()
    {
        Action tryCall = () => Result.Try<int, string>(() => throw new OperationCanceledException(), error => error.Message);

        tryCall.Should().ThrowExactly<OperationCanceledException>();
    }

    [Fact]
    public void Functional_try_should_convert_a_thrown_exception_to_failure()
    {
        Func<int, int> step = _ => throw new InvalidOperationException("boom");

        var result = step.Try(error => error.Message)(5);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("boom"));
    }

    [Fact]
    public async Task TryAsync_should_return_success_when_the_function_succeeds()
    {
        var result = await Result.TryAsync(() => Task.FromResult(5), error => error.Message);

        result.Handle(
            success => success.Should().Be(5),
            _ => throw new Exception("Expected success"));
    }

    [Fact]
    public async Task TryAsync_should_convert_a_faulted_task_to_failure()
    {
        var result = await Result.TryAsync<int, string>(() => Task.FromException<int>(new InvalidOperationException("boom")), error => error.Message);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("boom"));
    }

    [Fact]
    public async Task TryAsync_should_propagate_cancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Func<Task> tryAsync = () => Result.TryAsync<int, string>(() => Task.FromCanceled<int>(cancellation.Token), error => error.Message);

        await tryAsync.Should().ThrowExactlyAsync<TaskCanceledException>();
    }

    [Fact]
    public async Task Functional_try_async_should_convert_a_faulted_task_to_failure()
    {
        Func<int, Task<int>> step = _ => Task.FromException<int>(new InvalidOperationException("boom"));

        var result = await step.TryAsync(error => error.Message)(5);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("boom"));
    }

    [Fact]
    public void TryBind_should_convert_a_thrown_exception_to_failure()
    {
        Func<int, Result<int, string>> step = _ => throw new InvalidOperationException("boom");

        var result = step.TryBind(error => error.Message)(5);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("boom"));
    }

    [Fact]
    public void TryBind_should_pass_an_existing_failure_through_without_invoking_the_converter()
    {
        var invoked = false;
        Func<int, Result<int, string>> step = _ => "existing";

        var result = step.TryBind(error =>
        {
            invoked = true;
            return error.Message;
        })(5);

        invoked.Should().BeFalse();
        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("existing"));
    }

    [Fact]
    public async Task TryBindAsync_should_convert_a_faulted_task_to_failure()
    {
        Func<int, Task<Result<int, string>>> step = _ => Task.FromException<Result<int, string>>(new InvalidOperationException("boom"));

        var result = await step.TryBindAsync(error => error.Message)(5);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("boom"));
    }

    [Fact]
    public async Task TryBindAsync_should_pass_an_existing_failure_through()
    {
        Func<int, Task<Result<int, string>>> step = _ => Task.FromResult<Result<int, string>>("existing");

        var result = await step.TryBindAsync(error => error.Message)(5);

        result.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be("existing"));
    }
}