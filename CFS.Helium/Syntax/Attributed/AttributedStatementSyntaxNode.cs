using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public abstract class AttributedStatementSyntaxNode
    {
        public Context Context { get; }

        public StatementSyntaxNode Inner { get; }

        public AttributedModuleSyntaxNode Module { get; set; }

        internal AttributedStatementSyntaxNode(Context context, StatementSyntaxNode inner)
        {
            Context = context;
            Inner = inner;
        }
    }
}