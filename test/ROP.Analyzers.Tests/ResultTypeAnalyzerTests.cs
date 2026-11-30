using System.Collections.Immutable;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;

namespace EdCourtenay.ROP.Analyzers.Tests;

public class ResultTypeAnalyzerTests
{
    [Fact]
    public async Task Reports_when_success_and_failure_types_are_the_same()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, int> M() => throw new System.Exception(); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultTypeAnalyzer.DiagnosticId);
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
        diagnostic.GetMessage().Should().Contain("'Result<int, int>'");
    }

    [Fact]
    public async Task Does_not_report_when_the_types_differ()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_another_type_named_Result()
    {
        var diagnostics = await Analyze("public class Result<T1, T2> { } public class C { public Result<int, int> M() => throw new System.Exception(); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Reports_when_the_same_type_is_annotated_as_nullable()
    {
        var diagnostics = await Analyze("#nullable enable\npublic class C { public EdCourtenay.ROP.Result<string, string?> M() => throw new System.Exception(); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultTypeAnalyzer.DiagnosticId);
    }

    [Fact]
    public async Task Reports_when_the_type_is_used_inside_another_generic_type()
    {
        var diagnostics = await Analyze("public class C { public System.Collections.Generic.List<EdCourtenay.ROP.Result<int, int>> M() => throw new System.Exception(); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultTypeAnalyzer.DiagnosticId);
    }

    private static Task<ImmutableArray<Diagnostic>> Analyze(string source) =>
        AnalyzerTestHost.Analyze(source, new ResultTypeAnalyzer());
}