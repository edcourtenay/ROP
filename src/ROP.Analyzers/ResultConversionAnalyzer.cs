using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EdCourtenay.ROP.Analyzers;

/// <summary>Reports <c>Result&lt;TSuccess, TFailure&gt;</c> uses where one track type is implicitly convertible to the other.</summary>
/// <remarks>When one track type is implicitly convertible to the other, values can silently bind to the more specific track, so the analyzer reports such uses.</remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ResultConversionAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The identifier of the diagnostic reported by this analyzer.</summary>
    public const string DiagnosticId = "ROP0003";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        "Result track types must not be implicitly convertible",
        "'Result<{0}, {1}>' has track types where one is implicitly convertible to the other, so a value can silently bind to the more specific track",
        "Usage",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "When one track type is implicitly convertible to the other, values may bind to the more specific track instead of the intended one; prefer unrelated types for the two tracks.");

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeGenericName, SyntaxKind.GenericName);
    }

    private static void AnalyzeGenericName(SyntaxNodeAnalysisContext context)
    {
        var genericName = (GenericNameSyntax)context.Node;

        if (genericName.Identifier.ValueText != ResultTypeSymbols.TypeName
            || genericName.TypeArgumentList.Arguments.Count != 2)
        {
            return;
        }

        if (ResultTypeSymbols.GetResultType(context.SemanticModel.GetSymbolInfo(genericName, context.CancellationToken).Symbol) is not { } resultType)
        {
            return;
        }

        var success = resultType.TypeArguments[0];
        var failure = resultType.TypeArguments[1];

        if (success.TypeKind is TypeKind.Error or TypeKind.TypeParameter
            || failure.TypeKind is TypeKind.Error or TypeKind.TypeParameter
            || SymbolEqualityComparer.Default.Equals(success, failure))
        {
            return;
        }

        var compilation = context.SemanticModel.Compilation;

        if (!compilation.ClassifyConversion(success, failure).IsImplicit
            && !compilation.ClassifyConversion(failure, success).IsImplicit)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, genericName.GetLocation(), success.ToDisplayString(), failure.ToDisplayString()));
    }
}