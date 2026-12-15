using CFS.Helium.Analysis;
using CFS.Helium.Syntax.Attributed;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.IO;
using System.Linq;

namespace CFS.Helium.Generation
{
    [Generator]
    public class EntryPointSourceGenerator : IIncrementalGenerator
    {
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            var moduleValuesProvider = context.AdditionalTextsProvider
                .Where(x => x.Path.ToLowerInvariant().EndsWith(".gb"))
                .Collect()
                .SelectMany((x, ct) =>
                {
                    Compiler compiler = new Compiler();
                    foreach (AdditionalText additionalText in x)
                    {
                        using (StringReader reader = new StringReader(additionalText.GetText().ToString()))
                        {
                            if (!compiler.TryAddModule(reader, Path.GetFileName(additionalText.Path)))
                            {
                                throw new CompilerException($"Duplicate input module found in file: \"{additionalText.Path}\"");
                            }
                        }
                    }
                    return compiler.VerifyAll().Values;
                });

            var entryPointValuesProvider = context.SyntaxProvider
                .ForAttributeWithMetadataName(
                "CFS.Helium.Generation.EntryPointAttribute",
                (x, ct) => true,
                (x, ct) => ((MethodDeclarationSyntax)x.TargetNode, (ClassDeclarationSyntax)x.TargetNode.Parent, (NamespaceDeclarationSyntax)x.TargetNode.Parent.Parent)
                ).Collect();

            context.RegisterSourceOutput(moduleValuesProvider.Collect().Combine(entryPointValuesProvider), (ctx, x) =>
            {
                AttributeSyntax atr = x.Right[0].Item1.AttributeLists.SelectMany(y => y.Attributes).Single();
                ClassDeclarationSyntax src = x.Right[0].Item2;

                string moduleName = atr.ArgumentList?.Arguments[0].Expression.ToString();
                AttributedModuleSyntaxNode mod = x.Left.SingleOrDefault(y => $"\"{y.Name}\"" == moduleName);
                if (mod is null) throw new System.ArgumentException($"No module with name {moduleName} could be found for use as entry point.");

                ClassDeclarationSyntax dst = SyntaxFactory.ClassDeclaration(src.Identifier.Text)
                    .AddModifiers(SyntaxFactory.ParseToken("public"), SyntaxFactory.ParseToken("partial"))
                    .AddMembers(SyntaxFactory.MethodDeclaration(SyntaxFactory.ParseTypeName("int"), x.Right[0].Item1.Identifier.Text)
                    .AddModifiers(SyntaxFactory.ParseToken("public"), SyntaxFactory.ParseToken("static"), SyntaxFactory.ParseToken("partial"))
                    .AddParameterListParameters(
                        SyntaxFactory.Parameter(SyntaxFactory.Identifier("args"))
                        .WithType(SyntaxFactory.ParseTypeName("string[]")))
                    .WithBody(SyntaxFactory.Block(mod.Statements.Where(
                        y => y is AttributedDefinitionStatementSyntaxNode def &&
                        def.IdentifierList.Identifiers[0].Name == "_")
                        .Cast<AttributedDefinitionStatementSyntaxNode>()
                        .Select(y => SyntaxFactory.ExpressionStatement(
                            y.Expression.Transform(null, null).Item2 is SequenceValueType
                            ? SyntaxFactory.InvocationExpression(
                                SyntaxFactory.MemberAccessExpression(
                                    SyntaxKind.SimpleMemberAccessExpression,
                                    y.Expression.Transform(null, null).Item1,
                                    SyntaxFactory.IdentifierName("ToArray")
                                    ))
                            : y.Expression.Transform(null, null).Item1))
                        .ToArray()))
                    .AddBodyStatements(SyntaxFactory.ParseStatement("return 0;")));

                SourceText sourceText = SyntaxFactory.FileScopedNamespaceDeclaration(
                    ((NamespaceDeclarationSyntax)src.Parent).Name)
                    .AddUsings(
                        SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("CFS.Helium.Generated")),
                        SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("System.Numerics"))
                        )
                    .AddMembers(dst)
                    .NormalizeWhitespace()
                    .GetText(System.Text.Encoding.UTF8);
                ctx.AddSource($"{src.Identifier.Text}.g.cs", sourceText);
            });

            context.RegisterSourceOutput(moduleValuesProvider, (ctx, mod) =>
            {
                SourceText sourceText = SyntaxFactory.FileScopedNamespaceDeclaration(
                    SyntaxFactory.ParseName("CFS.Helium.Generated")
                    )
                .AddUsings(SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("System.Numerics")))
                .AddMembers(mod.Transform())
                .NormalizeWhitespace()
                .GetText(System.Text.Encoding.UTF8);
                ctx.AddSource($"{mod.Name}.cs", sourceText);
            });
        }
    }
}
