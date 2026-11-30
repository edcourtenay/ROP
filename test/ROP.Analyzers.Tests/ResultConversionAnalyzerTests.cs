using System.Collections.Immutable;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;

namespace EdCourtenay.ROP.Analyzers.Tests;

public class ResultConversionAnalyzerTests
{
    [Theory]
    [InlineData("object", "string")]
    [InlineData("long", "int")]
    [InlineData("System.Collections.Generic.IEnumerable<int>", "System.Collections.Generic.List<int>")]
    [InlineData("System.Exception", "System.InvalidOperationException")]
    public async Task Reports_when_a_track_type_is_implicitly_convertible(string success, string failure)
    {
        var diagnostics = await Analyze($"public class C {{ public EdCourtenay.ROP.Result<{success}, {failure}> M() => throw new System.Exception(); }}");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultConversionAnalyzer.DiagnosticId);
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
    }

    [Fact]
    public async Task Reports_with_the_track_type_names()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<object, string> M() => throw new System.Exception(); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.GetMessage().Should().Contain("'Result<object, string>'");
    }

    [Fact]
    public async Task Does_not_report_unrelated_track_types()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_identical_track_types()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, int> M() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_nullability_annotated_track_types()
    {
        var diagnostics = await Analyze("#nullable enable\npublic class C { public EdCourtenay.ROP.Result<string, string?> M() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_type_parameters()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<T, object> M<T>() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_another_type_named_Result()
    {
        var diagnostics = await Analyze("public class Result<T1, T2> { } public class C { public Result<object, string> M() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    private static Task<ImmutableArray<Diagnostic>> Analyze(string source) =>
        AnalyzerTestHost.Analyze(source, new ResultConversionAnalyzer());
}