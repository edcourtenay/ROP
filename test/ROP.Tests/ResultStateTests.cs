using System;
using System.Threading.Tasks;

#pragma warning disable ROP0002 // the tests deliberately create default results

namespace EdCourtenay.ROP.Tests;

public class ResultStateTests
{
    [Fact]
    public void IsValid_should_be_true_for_a_success()
    {
        Result<int, string> result = 5;

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void IsValid_should_be_true_for_a_failure()
    {
        Result<int, string> result = "boom";

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void IsValid_should_be_false_for_a_default_result()
    {
        var result = default(Result<int, string>);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_should_be_false_for_a_null_reference_track()
    {
        string? value = null;
        Result<string, int[]> result = value!;

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_should_be_false_for_a_null_nullable_value_type_track()
    {
        Result<int?, string> result = (int?)null;

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ToString_should_describe_a_success()
    {
        Result<int, string> result = 5;

        result.ToString().Should().Be("Success: 5");
    }

    [Fact]
    public void ToString_should_describe_a_failure()
    {
        Result<int, string> result = "boom";

        result.ToString().Should().Be("Failure: boom");
    }

    [Fact]
    public void ToString_should_describe_an_uninitialised_result()
    {
        var result = default(Result<int, string>);

        result.ToString().Should().Be("(uninitialised)");
    }

    [Fact]
    public void Operations_should_throw_for_a_default_result()
    {
        var result = default(Result<int, string>);

        Action bind = () => result.Bind(x => (Result<int, string>)(x + 1));
        Action bindFailure = () => result.BindFailure(_ => (Result<int, string>)(-1));
        Action map = () => result.Map(x => x + 1);
        Action mapFailure = () => result.MapFailure(error => error + "!");
        Action tee = () => result.Tee(_ => { });
        Action teeFailure = () => result.TeeFailure(_ => { });
        Action handle = () => result.Handle(_ => { }, _ => { });
        Action merge = () => result.Merge(_ => 0, _ => 1);

        bind.Should().Throw<ArgumentOutOfRangeException>();
        bindFailure.Should().Throw<ArgumentOutOfRangeException>();
        map.Should().Throw<ArgumentOutOfRangeException>();
        mapFailure.Should().Throw<ArgumentOutOfRangeException>();
        tee.Should().Throw<ArgumentOutOfRangeException>();
        teeFailure.Should().Throw<ArgumentOutOfRangeException>();
        handle.Should().Throw<ArgumentOutOfRangeException>();
        merge.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Operations_should_throw_for_null_backed_results()
    {
        string? value = null;
        Result<string, int[]> nullReference = value!;
        Result<int?, string> nullNullable = (int?)null;

        Action bind = () => nullReference.Bind(x => (Result<string, int[]>)(x + "!"));
        Action map = () => nullNullable.Map(x => x ?? 0);

        bind.Should().Throw<ArgumentOutOfRangeException>();
        map.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public async Task Asynchronous_operations_should_throw_for_a_default_result()
    {
        var result = default(Result<int, string>);

        Func<Task> bindAsync = () => result.BindAsync(x => Task.FromResult<Result<int, string>>(x + 1));
        Func<Task> mapAsync = () => result.MapAsync(x => Task.FromResult(x + 1));
        Func<Task> handleAsync = () => result.HandleAsync(_ => Task.CompletedTask, _ => Task.CompletedTask);
        Func<Task> mergeAsync = () => result.MergeAsync(_ => Task.FromResult(0), _ => Task.FromResult(1));

        await bindAsync.Should().ThrowAsync<ArgumentOutOfRangeException>();
        await mapAsync.Should().ThrowAsync<ArgumentOutOfRangeException>();
        await handleAsync.Should().ThrowAsync<ArgumentOutOfRangeException>();
        await mergeAsync.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }
}