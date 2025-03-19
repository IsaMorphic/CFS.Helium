using System.Linq;
using CFS.Helium.Analysis;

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
    }
}
