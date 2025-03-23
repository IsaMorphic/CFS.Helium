using CFS.Helium.Analysis;

namespace CFS.Helium.Syntax.Attributed
{
    public abstract class AttributedStatementSyntaxNode
    {
        public Context Context { get; }

        public AttributedModuleSyntaxNode Module { get; }

        public StatementSyntaxNode Inner { get; }

        internal AttributedStatementSyntaxNode(Context context, AttributedModuleSyntaxNode module, StatementSyntaxNode inner)
        {
            Context = context;
            Module = module;
            Inner = inner;
        }
    }
}