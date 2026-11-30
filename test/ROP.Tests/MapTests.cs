using System;
using System.Threading.Tasks;

namespace EdCourtenay.ROP.Tests;

public class MapTests
{
    [Theory]
    [InlineData(10, true)]
    [InlineData(30, false)]
    public void Map_should_return_expected_success_result(int value, bool expectedSuccess)
    {
        Inner.CheckMethod(value)
            .Map(Inner.MapMethod)
            .Handle(onSuccess =>
            {
                expectedSuccess.Should().BeTrue();
                onSuccess.Should().Be($"Number is {value}");
            }, onFailure =>
            {
                expectedSuccess.Should().BeFalse();
                onFailure.Should().Be(new Error.NumberTooLarge());
            });
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(30, false)]
    public void Functional_map_should_return_expected_success_result(int value, bool expectedSuccess)
    {
        Inner.CheckProperty
            .Map(Inner.MapProperty)
            .Handle(onSuccess =>
            {
                expectedSuccess.Should().BeTrue();
                onSuccess.Should().Be($"Number is {value}");
            }, onFailure =>
            {
                expectedSuccess.Should().BeFalse();
                onFailure.Should().Be(new Error.NumberTooLarge());
            })
            .Invoke(value);
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(30, false)]
    public async Task Asynchronous_map_should_return_expected_success_result(int value, bool expectedSuccess)
    {
        var result = await Inner.CheckMethod(value).MapAsync(x => Task.FromResult($"Number is {x}"));

        result.Handle(onSuccess =>
        {
            expectedSuccess.Should().BeTrue();
            onSuccess.Should().Be($"Number is {value}");
        }, onFailure =>
        {
            expectedSuccess.Should().BeFalse();
            onFailure.Should().Be(new Error.NumberTooLarge());
        });
    }

    [Theory]
    [InlineData(10, true)]
    [InlineData(30, false)]
    public async Task Functional_asynchronous_map_should_return_expected_success_result(int value, bool expectedSuccess)
    {
        var result = await Inner.CheckProperty.MapAsync(x => Task.FromResult($"Number is {x}")).Invoke(value);

        result.Handle(onSuccess =>
        {
            expectedSuccess.Should().BeTrue();
            onSuccess.Should().Be($"Number is {value}");
        }, onFailure =>
        {
            expectedSuccess.Should().BeFalse();
            onFailure.Should().Be(new Error.NumberTooLarge());
        });
    }

    [Fact]
    public async Task Asynchronous_map_should_pass_failure_through_unchanged()
    {
        var invoked = false;
        Result<int, Error> result = new Error.NumberTooLarge();

        var mapped = await result.MapAsync(x =>
        {
            invoked = true;
            return Task.FromResult($"Number is {x}");
        });

        invoked.Should().BeFalse();
        mapped.Handle(
            _ => throw new Exception("Expected failure"),
            failure => failure.Should().Be(new Error.NumberTooLarge()));
    }

    [Fact]
    public async Task MapAsync_should_transform_a_task_result()
    {
        var task = Task.FromResult<Result<int, Error>>(5);

        var result = await task.MapAsync(x => Task.FromResult($"Number is {x}"));

        result.Handle(
            success => success.Should().Be("Number is 5"),
            _ => throw new Exception("Expected success"));
    }

    private static class Inner
    {
        public static Func<int, string> MapProperty { get; }
            = MapMethod;

        public static string MapMethod(int i)
            => $"Number is {i}";

        public static Func<int, Result<int, Error>> CheckProperty { get; }
            = CheckMethod;

        public static Result<int, Error> CheckMethod(int i)
            => i < 20
                ? i
                : new Error.NumberTooLarge();
    }

    public closed record Error
    {
        public record NumberTooLarge : Error;
        public record NumberTooSmall : Error;
    }
}