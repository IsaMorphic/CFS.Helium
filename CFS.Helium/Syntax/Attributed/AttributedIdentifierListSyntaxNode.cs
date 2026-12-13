using CFS.Helium.Analysis;
using System.Linq;

namespace CFS.Helium.Syntax.Attributed
{
    public class AttributedIdentifierListSyntaxNode
    {
        public Context Context { get; }

        public IdentifierListSyntaxNode Inner { get; }

        public int IdentifierCount => Identifiers.Length;

        public AttributedIdentifierSyntaxNode[] Identifiers { get; }

        internal AttributedIdentifierListSyntaxNode(Context context, IdentifierListSyntaxNode inner)
        {
            Context = context;
            Inner = inner;
            Identifiers = inner.Identifiers
                .Select(x => x.CreateAttributed(Context))
                .ToArray();
        }
    }
}
