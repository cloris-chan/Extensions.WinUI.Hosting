using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Cloris.Extensions.WinUI.Hosting.Generator;

[Generator]
public sealed class XamlMetadataProviderGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor MultipleProviders = new(
        "EWH001",
        "Multiple XAML metadata providers",
        "The application must contain exactly one generated XamlMetaDataProvider",
        "Cloris.Extensions.WinUI.Hosting",
        DiagnosticSeverity.Error,
        true);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var providers = context.SyntaxProvider
            .CreateSyntaxProvider(
                static (node, _) => node is ClassDeclarationSyntax { Identifier.ValueText: "XamlMetaDataProvider" },
                static (context, cancellationToken) => FindProvider(context, cancellationToken))
            .Where(static provider => provider is not null)
            .Select(static (provider, _) => provider!)
            .Collect();

        context.RegisterSourceOutput(providers, static (context, providers) => GenerateRegistration(context, providers));
    }

    private static INamedTypeSymbol? FindProvider(GeneratorSyntaxContext context, CancellationToken cancellationToken)
    {
        if (context.Node is not ClassDeclarationSyntax declaration ||
            context.SemanticModel.GetDeclaredSymbol(declaration, cancellationToken) is not INamedTypeSymbol type)
        {
            return null;
        }

        var compilation = context.SemanticModel.Compilation;
        var metadataProvider = compilation.GetTypeByMetadataName("Microsoft.UI.Xaml.Markup.IXamlMetadataProvider");

        if (metadataProvider is null ||
            type.IsAbstract ||
            type.Arity != 0 ||
            !type.AllInterfaces.Contains(metadataProvider, SymbolEqualityComparer.Default) ||
            !type.ContainingNamespace.Name.EndsWith("_XamlTypeInfo", StringComparison.Ordinal) ||
            !type.InstanceConstructors.Any(constructor =>
                constructor.Parameters.IsEmpty && compilation.IsSymbolAccessibleWithin(constructor, compilation.Assembly)))
        {
            return null;
        }

        return type;
    }

    private static void GenerateRegistration(SourceProductionContext context, ImmutableArray<INamedTypeSymbol> providers)
    {
        if (providers.IsDefaultOrEmpty)
        {
            return;
        }

        var distinctProviders = providers.Distinct(SymbolEqualityComparer.Default).ToArray();

        if (distinctProviders.Length > 1)
        {
            context.ReportDiagnostic(Diagnostic.Create(MultipleProviders, Location.None));
            return;
        }

        var provider = distinctProviders[0]!;
        var providerName = provider.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        context.AddSource(
            "ExtensionsWinUIHosting.XamlMetadataProviderRegistration.g.cs",
            $$"""
            using System.Runtime.CompilerServices;

            namespace Cloris.Extensions.WinUI.Hosting.Generated;

            internal static class XamlMetadataProviderRegistration
            {
                [ModuleInitializer]
                internal static void Initialize()
                {
                    global::Cloris.Extensions.WinUI.Hosting.XamlMetadataProviderRegistry.Register(static () => new {{providerName}}());
                }
            }
            """);
    }
}
