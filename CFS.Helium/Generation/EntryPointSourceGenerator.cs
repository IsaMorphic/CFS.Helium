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
                            if (!compiler.TryAddModule(reader))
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
                (x, ct) => (MethodDeclarationSyntax)x.TargetNode
                ).Collect();

            context.RegisterSourceOutput(moduleValuesProvider.Collect().Combine(entryPointValuesProvider), (ctx, x) =>
            {
                AttributeSyntax atr = x.Right[0].AttributeLists.SelectMany(y => y.Attributes).Single(y => y.Name.ToString() == "EntryPoint");
                ClassDeclarationSyntax src = x.Right[0].Parent as ClassDeclarationSyntax;

                AttributedModuleSyntaxNode mod = x.Left.Single(y => $"\"{y.Name}\"" == atr.ArgumentList.Arguments[0].Expression.ToString());
                ClassDeclarationSyntax dst = SyntaxFactory.ClassDeclaration(src.Identifier.Text)
                    .AddModifiers(SyntaxFactory.ParseToken("public"), SyntaxFactory.ParseToken("partial"))
                    .AddMembers(SyntaxFactory.MethodDeclaration(SyntaxFactory.ParseTypeName("int"), x.Right[0].Identifier.Text)
                    .AddModifiers(SyntaxFactory.ParseToken("public"), SyntaxFactory.ParseToken("static"))
                    .WithBody(SyntaxFactory.Block(mod.Statements.Where(
                        y => y is AttributedDefinitionStatementSyntaxNode def &&
                        def.IdentifierList.Identifiers[0].Name == "_")
                        .Select(y => SyntaxFactory.ExpressionStatement(
                            ((AttributedDefinitionStatementSyntaxNode)y).Expression.Transform(null)
                            ))
                        .ToArray())));

                SourceText sourceText = SyntaxFactory.FileScopedNamespaceDeclaration(
                    ((NamespaceDeclarationSyntax)dst.Parent).Name)
                    .AddUsings(SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("CFS.Helium.Generated")))
                    .AddMembers(mod.Transform())
                    .GetText();
                ctx.AddSource($"{src.Identifier.Text}.g.cs", sourceText);
            });

            context.RegisterSourceOutput(moduleValuesProvider, (ctx, mod) =>
            {
                SourceText sourceText = SyntaxFactory.FileScopedNamespaceDeclaration(
                    SyntaxFactory.ParseName("CFS.Helium.Generated")
                    ).AddMembers(mod.Transform()).GetText();
                ctx.AddSource($"{mod.Name}.cs", sourceText.ToString());
            });
        }
    }
}
