using System.Collections.Immutable;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;

namespace EdCourtenay.ROP.Analyzers.Tests;

public class ResultDefaultAnalyzerTests
{
    [Fact]
    public async Task Reports_when_a_result_is_created_with_default_of_type()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => default(EdCourtenay.ROP.Result<int, string>); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultDefaultAnalyzer.DiagnosticId);
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning);
    }

    [Fact]
    public async Task Reports_when_a_result_is_created_with_the_default_literal()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => default; }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultDefaultAnalyzer.DiagnosticId);
    }

    [Fact]
    public async Task Reports_when_a_result_is_created_with_an_empty_constructor()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => new EdCourtenay.ROP.Result<int, string>(); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultDefaultAnalyzer.DiagnosticId);
    }

    [Fact]
    public async Task Reports_when_a_result_is_created_with_target_typed_new()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => new(); }");

        var diagnostic = diagnostics.Should().ContainSingle().Subject;
        diagnostic.Id.Should().Be(ResultDefaultAnalyzer.DiagnosticId);
    }

    [Fact]
    public async Task Does_not_report_a_case_constructor()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string> M() => new EdCourtenay.ROP.Result<int, string>(5); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_default_for_other_types()
    {
        var diagnostics = await Analyze("public class C { public int M() => default; public int? N() => default(int?); }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_a_nullable_result()
    {
        var diagnostics = await Analyze("public class C { public EdCourtenay.ROP.Result<int, string>? M() => default; }");

        diagnostics.Should().BeEmpty();
    }

    [Fact]
    public async Task Does_not_report_default_for_another_type_named_Result()
    {
        var diagnostics = await Analyze("public class Result<T1, T2> { } public class C { public Result<int, int> M() => default; }");

        diagnostics.Should().BeEmpty();
    }

    private static Task<ImmutableArray<Diagnostic>> Analyze(string source) =>
        AnalyzerTestHost.Analyze(source, new ResultDefaultAnalyzer());
}