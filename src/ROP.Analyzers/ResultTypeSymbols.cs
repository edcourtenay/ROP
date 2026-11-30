using Microsoft.CodeAnalysis;

namespace EdCourtenay.ROP.Analyzers;

/// <summary>Recognises <c>EdCourtenay.ROP.Result&lt;TSuccess, TFailure&gt;</c>.</summary>
internal static class ResultTypeSymbols
{
    /// <summary>The simple name of the result type.</summary>
    public const string TypeName = "Result";

    private const string Namespace = "EdCourtenay.ROP";
    private const string MetadataName = "Result`2";

    /// <summary>Returns the two-argument result type when <paramref name="symbol"/> is it; otherwise <see langword="null"/>.</summary>
    public static INamedTypeSymbol? GetResultType(ISymbol? symbol)
    {
        return symbol is INamedTypeSymbol { TypeArguments.Length: 2 } result
            && result.MetadataName == MetadataName
            && result.ContainingNamespace?.ToDisplayString() == Namespace
            ? result
            : null;
    }
}