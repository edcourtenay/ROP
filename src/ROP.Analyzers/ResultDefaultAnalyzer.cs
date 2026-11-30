using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace EdCourtenay.ROP.Analyzers;

/// <summary>Reports <c>Result&lt;TSuccess, TFailure&gt;</c> values created with a default initialisation.</summary>
/// <remarks>A default-initialised result matches neither track and every operation throws when given one, so the analyzer reports such creations.</remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ResultDefaultAnalyzer : DiagnosticAnalyzer
{
    /// <summary>The identifier of the diagnostic reported by this analyzer.</summary>
    public const string DiagnosticId = "ROP0002";

    private static readonly DiagnosticDescriptor Rule = new(
        DiagnosticId,
        "Result must not be default-initialised",
        "A Result created this way matches neither track; IsValid reports false and every operation throws ArgumentOutOfRangeException",
        "Usage",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Result<TSuccess, TFailure> must be created from one of its cases; a default-initialised value cannot be told apart from a success or failure.");

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeDefaultExpression, SyntaxKind.DefaultExpression, SyntaxKind.DefaultLiteralExpression);
        context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, SyntaxKind.ObjectCreationExpression, SyntaxKind.ImplicitObjectCreationExpression);
    }

    private static void AnalyzeDefaultExpression(SyntaxNodeAnalysisContext context)
    {
        var typeInfo = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken);
        var type = context.Node.IsKind(SyntaxKind.DefaultLiteralExpression) ? typeInfo.ConvertedType : typeInfo.Type;

        if (ResultTypeSymbols.GetResultType(type) is null)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, context.Node.GetLocation()));
    }

    private static void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
    {
        var argumentList = context.Node switch
        {
            ObjectCreationExpressionSyntax creation => creation.ArgumentList,
            ImplicitObjectCreationExpressionSyntax implicitCreation => implicitCreation.ArgumentList,
            _ => null
        };

        if (argumentList is { Arguments.Count: > 0 })
        {
            return;
        }

        var typeInfo = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken);
        var type = context.Node is ImplicitObjectCreationExpressionSyntax
            ? typeInfo.Type ?? typeInfo.ConvertedType
            : typeInfo.Type;

        if (ResultTypeSymbols.GetResultType(type) is null)
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(Rule, context.Node.GetLocation()));
    }
}