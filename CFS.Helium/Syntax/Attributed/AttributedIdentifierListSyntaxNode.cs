using System.Linq;
using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed;

public class AttributedIdentifierListSyntaxNode
{
    public Context Context { get; }

    public IdentifierListSyntaxNode Inner { get; }

    public AttributedIdentifierSyntaxNode[] Identifiers { get; }

    public AttributedIdentifierListSyntaxNode(Context context, IdentifierListSyntaxNode inner)
    {
        Context = context;
        Inner = inner;
        Identifiers = inner.Identifiers
            .Select(x => x.CreateAttributed(Context))
            .ToArray();
    }
}
