using System.Linq;
using CFS.Helium.Analysis;
using CFS.Helium.Parsing;

namespace CFS.Helium.Syntax.Attributed;

public class AttributedModuleSyntaxNode
{
    public Context Context { get; }

    public ModuleSyntaxNode Inner { get; }

    public AttributedStatementSyntaxNode[] Statements { get; }

    public AttributedModuleSyntaxNode(Context context, ModuleSyntaxNode inner) 
    {
        Context = context;
        Inner = inner;
        Statements = inner.Statements
            .Select(x => x.CreateAttributed(context))
            .ToArray();

        AttributedModuleStatementSyntaxNode? moduleDeclaration = Statements
            .Select(x => x as AttributedModuleStatementSyntaxNode)
            .SkipWhile(x => x is null)
            .FirstOrDefault();
        if (moduleDeclaration is null || moduleDeclaration.Identifier.Name == "_")
        {
            throw new ParserException("Module declaration statement is invalid or missing.");
        }
    }
}
